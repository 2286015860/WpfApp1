using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using WpfApp1.Data;
using WpfApp1.Models;

namespace WpfApp1.Pages
{
    /// <summary>
    /// RecipePage.xaml 的交互逻辑
    /// </summary>
    public partial class RecipePage : UserControl
    {
        private ObservableCollection<Recipe> recipes;
        private ObservableCollection<Recipe> filteredRecipes;
        private List<Recipe> allRecipes;

        public RecipePage()
        {
            InitializeComponent();
            
            // 初始化数据库
            RecipeDatabase.InitializeDatabase();
            
            // 初始化配方集合
            recipes = new ObservableCollection<Recipe>();
            filteredRecipes = new ObservableCollection<Recipe>();
            allRecipes = new List<Recipe>();
            RecipeDataGrid.ItemsSource = recipes;
            
            // 加载配方数据
            LoadRecipes();
        }

        #region 数据加载方法

        /// <summary>
        /// 加载配方列表
        /// </summary>
        private void LoadRecipes()
        {
            try
            {
                recipes.Clear();
                allRecipes.Clear();
                var recipeList = RecipeDatabase.GetAllRecipes();
                foreach (var recipe in recipeList)
                {
                    recipes.Add(recipe);
                    allRecipes.Add(recipe);
                }
                
                // 禁用 DataGrid 的自动添加行功能，只能通过添加配方按钮新增
                RecipeDataGrid.CanUserAddRows = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载配方失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region 搜索方法

        /// <summary>
        /// 搜索配方
        /// </summary>
        private void SearchRecipes()
        {
            string recipeNumberFilter = SearchRecipeNumberTextBox.Text?.Trim().ToLower() ?? "";
            string recipeNameFilter = SearchRecipeNameTextBox.Text?.Trim().ToLower() ?? "";

            // 如果没有搜索条件，显示全部
            if (string.IsNullOrEmpty(recipeNumberFilter) && string.IsNullOrEmpty(recipeNameFilter))
            {
                recipes.Clear();
                foreach (var recipe in allRecipes)
                {
                    recipes.Add(recipe);
                }
                return;
            }

            // 模糊搜索
            var filteredList = allRecipes.Where(r =>
            {
                bool matchRecipeNumber = string.IsNullOrEmpty(recipeNumberFilter) ||
                                        (r.RecipeNumber?.ToLower().Contains(recipeNumberFilter) ?? false);
                bool matchRecipeName = string.IsNullOrEmpty(recipeNameFilter) ||
                                      (r.RecipeName?.ToLower().Contains(recipeNameFilter) ?? false);
                return matchRecipeNumber && matchRecipeName;
            }).ToList();

            recipes.Clear();
            foreach (var recipe in filteredList)
            {
                recipes.Add(recipe);
            }
        }

        /// <summary>
        /// 清空搜索条件
        /// </summary>
        private void ClearSearch()
        {
            SearchRecipeNumberTextBox.Text = "";
            SearchRecipeNameTextBox.Text = "";
            SearchRecipes();
        }

        #endregion

        #region 配方操作方法

        /// <summary>
        /// 添加新配方
        /// </summary>
        /// <returns>添加的配方对象</returns>
        private Recipe AddNewRecipe()
        {
            try
            {
                Recipe newRecipe = new Recipe();
                recipes.Add(newRecipe);
                
                // 滚动到新添加的配方
                RecipeDataGrid.ScrollIntoView(newRecipe);
                RecipeDataGrid.SelectedItem = newRecipe;
                
                // 聚焦到第一个单元格
                RecipeDataGrid.Focus();
                RecipeDataGrid.BeginEdit();
                
                return newRecipe;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"添加配方失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return null;
            }
        }

        /// <summary>
        /// 删除配方
        /// </summary>
        /// <param name="recipe">要删除的配方</param>
        /// <param name="showConfirm">是否显示确认对话框</param>
        /// <returns>是否删除成功</returns>
        private bool DeleteRecipe(Recipe recipe, bool showConfirm = true)
        {
            if (recipe == null)
            {
                MessageBox.Show("请先选择一个配方！", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            // 新配方直接从列表中移除
            if (recipe.Id == 0)
            {
                recipes.Remove(recipe);
                MessageBox.Show("配方已删除！", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
                return true;
            }

            // 显示确认对话框
            if (showConfirm)
            {
                var result = MessageBox.Show($"确定要删除配方 (配方号: {recipe.RecipeNumber}, 配方名称: {recipe.RecipeName}) 吗？", 
                    "确认删除", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result != MessageBoxResult.Yes)
                {
                    return false;
                }
            }

            try
            {
                bool success = RecipeDatabase.DeleteRecipe(recipe.Id);
                if (success)
                {
                    recipes.Remove(recipe);
                    MessageBox.Show("配方删除成功！", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
                    return true;
                }
                else
                {
                    MessageBox.Show("配方删除失败！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"删除配方失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        /// <summary>
        /// 保存单个配方
        /// </summary>
        /// <param name="recipe">要保存的配方</param>
        /// <param name="validateOnly">仅验证不保存</param>
        /// <returns>是否保存成功</returns>
        private bool SaveRecipe(Recipe recipe, bool validateOnly = false)
        {
            if (recipe == null)
            {
                MessageBox.Show("请先选择一个配方！", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            // 验证配方号
            if (string.IsNullOrWhiteSpace(recipe.RecipeNumber))
            {
                MessageBox.Show("配方号不能为空！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            // 确保配方号为整数
            if (!int.TryParse(recipe.RecipeNumber, out int recipeNumber))
            {
                MessageBox.Show("配方号必须为整数！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (recipeNumber < 1)
            {
                MessageBox.Show("配方号必须大于或等于 1！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            // 检查配方号是否重复
            if (IsRecipeNumberDuplicate(recipe))
            {
                MessageBox.Show($"配方号 {recipe.RecipeNumber} 已存在！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            // 验证轨迹号
            if (recipe.TrackNumber < 0)
            {
                MessageBox.Show("轨迹号不能为负数！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            // 验证水罐名称
            if (recipe.TankName < 0)
            {
                MessageBox.Show("水罐名称不能为负数！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            // 验证水罐液位
            if (recipe.TankLevel < 0)
            {
                MessageBox.Show("水罐液位不能为负数！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            // 验证水罐温度
            if (recipe.TankTemperature < -273.15f)
            {
                MessageBox.Show("水罐温度不能低于绝对零度！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            // 验证双控阀1（只能输入 0, 1, 2, 3）
            if (recipe.DualValve1 < 0 || recipe.DualValve1 > 3)
            {
                MessageBox.Show("双控阀1只能输入 0、1、2 或 3！\n0=不选, 1=A, 2=B, 3=C", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            // 验证双控阀2（只能输入 0, 1, 2, 3）
            if (recipe.DualValve2 < 0 || recipe.DualValve2 > 3)
            {
                MessageBox.Show("双控阀2只能输入 0、1、2 或 3！\n0=不选, 1=A, 2=B, 3=C", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            // 仅验证模式，不执行保存
            if (validateOnly)
            {
                return true;
            }

            try
            {
                if (recipe.Id == 0)
                {
                    // 新配方，插入数据库
                    int newId = RecipeDatabase.AddRecipe(recipe);
                    recipe.Id = newId;
                    MessageBox.Show("配方保存成功！", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // 已有配方，更新数据库
                    bool success = RecipeDatabase.UpdateRecipe(recipe);
                    if (success)
                    {
                        MessageBox.Show("配方更新成功！", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("配方更新失败！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存配方失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        /// <summary>
        /// 保存所有配方
        /// </summary>
        /// <returns>保存结果信息</returns>
        private string SaveAllRecipes()
        {
            // 确保所有编辑都已提交
            RecipeDataGrid.CommitEdit();
            RecipeDataGrid.Items.Refresh();
            
            // 收集已存在的配方号
            var existingRecipeNumbers = new HashSet<string>();
            foreach (var recipe in recipes)
            {
                if (recipe.Id > 0 && !string.IsNullOrWhiteSpace(recipe.RecipeNumber))
                {
                    existingRecipeNumbers.Add(recipe.RecipeNumber);
                }
            }

            int successCount = 0;
            int failCount = 0;
            var errorMessages = new List<string>();

            foreach (var recipe in recipes)
            {
                try
                {
                    // 验证配方数据
                    if (!ValidateRecipe(recipe, out string errorMessage))
                    {
                        errorMessages.Add($"配方号 {recipe.RecipeNumber ?? "未知"}: {errorMessage}");
                        failCount++;
                        continue;
                    }

                    // 检查配方号是否重复
                    if (recipe.Id == 0 && existingRecipeNumbers.Contains(recipe.RecipeNumber))
                    {
                        errorMessages.Add($"配方号 {recipe.RecipeNumber} 已存在！");
                        failCount++;
                        continue;
                    }

                    if (recipe.Id == 0)
                    {
                        int newId = RecipeDatabase.AddRecipe(recipe);
                        recipe.Id = newId;
                        existingRecipeNumbers.Add(recipe.RecipeNumber);
                    }
                    else
                    {
                        RecipeDatabase.UpdateRecipe(recipe);
                    }
                    successCount++;
                }
                catch (Exception ex)
                {
                    errorMessages.Add($"保存配方失败: {ex.Message}");
                    failCount++;
                }
            }

            string resultMessage = $"保存完成！\n成功: {successCount} 个\n失败: {failCount} 个";
            if (errorMessages.Count > 0)
            {
                resultMessage += "\n\n错误详情:\n" + string.Join("\n", errorMessages.Take(5));
            }
            
            return resultMessage;
        }

        /// <summary>
        /// 刷新配方列表
        /// </summary>
        private void RefreshRecipes()
        {
            try
            {
                LoadRecipes();
                MessageBox.Show("配方列表已刷新！", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"刷新配方列表失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region 验证方法

        /// <summary>
        /// 验证配方数据
        /// </summary>
        /// <param name="recipe">要验证的配方</param>
        /// <param name="errorMessage">错误信息</param>
        /// <returns>是否验证通过</returns>
        private bool ValidateRecipe(Recipe recipe, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (recipe == null)
            {
                errorMessage = "配方对象为空！";
                return false;
            }

            // 验证配方号
            if (string.IsNullOrWhiteSpace(recipe.RecipeNumber))
            {
                errorMessage = "配方号不能为空！";
                return false;
            }

            if (!int.TryParse(recipe.RecipeNumber, out int recipeNumber))
            {
                errorMessage = "配方号必须为整数！";
                return false;
            }

            if (recipeNumber < 1)
            {
                errorMessage = "配方号必须大于或等于 1！";
                return false;
            }

            // 验证轨迹号
            if (recipe.TrackNumber < 0)
            {
                errorMessage = "轨迹号不能为负数！";
                return false;
            }

            // 验证水罐名称
            if (recipe.TankName < 0)
            {
                errorMessage = "水罐名称不能为负数！";
                return false;
            }
            //验证双控阀1
            if (recipe.DualValve1 > 3 && recipe.DualValve1 < 0)
            {
                errorMessage = "双控阀状态无效，请输入0-3之前的整数！";
                return false;
            }
            //验证双控阀2
            if (recipe.DualValve2 > 3 && recipe.DualValve2 < 0)
            {
                errorMessage = "双控阀状态无效，请输入0-3之前的整数！";
                return false;
            }
            // 验证水罐液位
            if (recipe.TankLevel < 0)
            {
                errorMessage = "水罐液位不能为负数！";
                return false;
            }

            // 验证水罐温度
            if (recipe.TankTemperature < -273.15f)
            {
                errorMessage = "水罐温度不能低于绝对零度！";
                return false;
            }

            return true;
        }

        /// <summary>
        /// 检查配方号是否重复
        /// </summary>
        /// <param name="recipe">要检查的配方</param>
        /// <returns>是否重复</returns>
        private bool IsRecipeNumberDuplicate(Recipe recipe)
        {
            foreach (var existingRecipe in recipes)
            {
                if (existingRecipe != recipe && existingRecipe.RecipeNumber == recipe.RecipeNumber)
                {
                    return true;
                }
            }
            return false;
        }

        #endregion

        #region 事件处理方法

        /// <summary>
        /// 添加配方按钮点击事件
        /// </summary>
        private void AddRecipeButton_Click(object sender, RoutedEventArgs e)
        {
            AddNewRecipe();
        }

        /// <summary>
        /// 删除配方按钮点击事件
        /// </summary>
        private void DeleteRecipeButton_Click(object sender, RoutedEventArgs e)
        {
            if (RecipeDataGrid.SelectedItem is Recipe selectedRecipe)
            {
                DeleteRecipe(selectedRecipe, true);
            }
            else
            {
                MessageBox.Show("请先选择一个配方！", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// 刷新列表按钮点击事件
        /// </summary>
        private void RefreshRecipeButton_Click(object sender, RoutedEventArgs e)
        {
            RefreshRecipes();
        }

        /// <summary>
        /// 保存全部按钮点击事件
        /// </summary>
        private void SaveAllRecipeButton_Click(object sender, RoutedEventArgs e)
        {
            string resultMessage = SaveAllRecipes();
            MessageBox.Show(resultMessage, "保存结果", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>
        /// 搜索按钮点击事件
        /// </summary>
        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            SearchRecipes();
        }

        /// <summary>
        /// 清空搜索按钮点击事件
        /// </summary>
        private void ClearSearchButton_Click(object sender, RoutedEventArgs e)
        {
            ClearSearch();
        }
      
        /// <summary>
        /// 右键单击选中行
        /// </summary>
        private void RecipeDataGrid_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            // 获取点击位置的元素
            DependencyObject depObj = (DependencyObject)e.OriginalSource;
            
            // 向上查找 DataGridRow
            while (depObj != null && !(depObj is DataGridRow))
            {
                depObj = VisualTreeHelper.GetParent(depObj);
            }

            // 如果找到 DataGridRow，选中该行
            if (depObj is DataGridRow row)
            {
                RecipeDataGrid.SelectedItem = row.Item;
            }
        }

        /// <summary>
        /// 右键菜单删除配方
        /// </summary>
        private void DeleteRecipeMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (RecipeDataGrid.SelectedItem is Recipe selectedRecipe)
            {
                DeleteRecipe(selectedRecipe, true);
            }
            else
            {
                MessageBox.Show("请先选择一个配方！", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// 右键菜单保存配方
        /// </summary>
        private void SaveRecipeMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (RecipeDataGrid.SelectedItem is Recipe selectedRecipe)
            {
                // 确保数据绑定已更新
                RecipeDataGrid.CommitEdit();
                RecipeDataGrid.Items.Refresh();
                
                SaveRecipe(selectedRecipe, false);
            }
            else
            {
                MessageBox.Show("请先选择一个配方！", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        #endregion
    }
}
