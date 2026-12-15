#!/bin/bash

# Verificar que se pasó un nombre
if [ -z "$1" ]; then
    echo "❌ Error: Debes proporcionar un nombre para la vista."
    echo "Uso: ./new-avalonia-view.sh NombreDeLaVista [Ruta/De/Destino]"
    exit 1
fi

VIEW_NAME=$1
# Si se pasa un segundo argumento, se usa como ruta base, si no, se usa el directorio actual
BASE_DIR=${2:-"."}

# Crear la carpeta de la vista
VIEW_DIR="$BASE_DIR/$VIEW_NAME"
if [ -d "$VIEW_DIR" ]; then
    echo "⚠️  La carpeta $VIEW_DIR ya existe. Abortando para no sobrescribir."
    exit 1
fi
mkdir -p "$VIEW_DIR"

# Archivo 1: La Vista (.axaml)
cat <<EOF > "$VIEW_DIR/${VIEW_NAME}View.axaml"
<UserControl xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:vm="using:$VIEW_NAME.ViewModels"
             x:Class="$VIEW_NAME.Views.$VIEW_NAME"
             x:DataType="vm:${VIEW_NAME}ViewModel">
  <UserControl.Styles>
    <StyleInclude Source="avares://MiComanderaApp/${VIEW_DIR}/${VIEW_NAME}Styles.axaml" />
  </UserControl.Styles>
  
  <Grid>
    <TextBlock Text="Hola desde $VIEW_NAME" HorizontalAlignment="Center" VerticalAlignment="Center"/>
  </Grid>
</UserControl>
EOF

# Archivo 2: El Code-Behind (.axaml.cs)
cat <<EOF > "$VIEW_DIR/${VIEW_NAME}View.axaml.cs"
using Avalonia.Controls;

namespace $VIEW_NAME.Views;

public partial class ${VIEW_NAME}View : UserControl
{
    public ${VIEW_NAME}View()
    {
        InitializeComponent();
    }
}
EOF

# Archivo 3: El ViewModel (ViewModel.cs)
cat <<EOF > "$VIEW_DIR/${VIEW_NAME}ViewModel.cs"
using CommunityToolkit.Mvvm.ComponentModel;

namespace $VIEW_NAME.ViewModels;

public partial class ${VIEW_NAME}ViewModel : ObservableObject
{
    public ${VIEW_NAME}ViewModel()
    {
    }
}
EOF

# Archivo 4: Los Estilos (Styles.axaml)
cat <<EOF > "$VIEW_DIR/${VIEW_NAME}Styles.axaml"
<Styles xmlns="https://github.com/avaloniaui"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
    <Style Selector="TextBlock">
        <Setter Property="Foreground" Value="Gray"/>
    </Style>
</Styles>
EOF

echo "✅ Vista '$VIEW_NAME' creada exitosamente en $VIEW_DIR"
echo "📂 Archivos generados:"
echo "   - ${VIEW_NAME}View.axaml"
echo "   - ${VIEW_NAME}View.axaml.cs"
echo "   - ${VIEW_NAME}ViewModel.cs"
echo "   - ${VIEW_NAME}Styles.axaml"