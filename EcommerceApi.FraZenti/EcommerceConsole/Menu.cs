namespace EcommerceConsole;

using Spectre.Console;

public class Menu
{
    public static async Task ShowMenu()
    {
        bool wantToExit = false;

        while (!wantToExit)
        {
            Console.Clear();

            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<MenuOptions>()
                    .Title("Main Menu")
                    .UseConverter(PrintMainMenu)
                    .AddChoices(Enum.GetValues<MenuOptions>())
            );

            switch (choice){
                case MenuOptions.Categories:
                    await ShowCategoryMenu();
                    break;

                case MenuOptions.Products:
                    await ShowProductMenu();
                    break;

                case MenuOptions.Sales:
                    await ShowSaleMenu();
                    break;
                
                case MenuOptions.Exit:
                    wantToExit = true;
                    Console.WriteLine("Exiting the application. Goodbye!");
                    break;
            }
        }   
    }

    public static async Task ShowCategoryMenu()
    {
        bool wantToGoBack = false;

        while (!wantToGoBack)
        {
            Console.Clear();

            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<CategoryOptions>()
                    .Title("Category Menu")
                    .UseConverter(PrintCategoryMenu)
                    .AddChoices(Enum.GetValues<CategoryOptions>())
            );

            switch (choice)
            {
                case CategoryOptions.CreateCategory:
                    await CategoryService.CreateCategory();
                    break;

                case CategoryOptions.ListCategories:
                    await CategoryService.GetCategories();
                    break;
                    
                case CategoryOptions.GetCategoryById:
                    await CategoryService.GetCategory();
                    break;

                case CategoryOptions.HideShowCategory:
                    await CategoryService.HideShowCategory();
                    break;

                case CategoryOptions.BackToMainMenu:
                    wantToGoBack = true;
                    break;
            }

            if (!wantToGoBack)
            {
                WaitForKey();
            }
        }
    }

    public static async Task ShowProductMenu()
    {
        bool wantToGoBack = false;

        while (!wantToGoBack)
        {
            Console.Clear();

            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<ProductOptions>()
                    .Title("Product Menu")
                    .UseConverter(PrintProductMenu)
                    .AddChoices(Enum.GetValues<ProductOptions>())
            );

            switch (choice)
            {
                case ProductOptions.CreateProduct:
                    await ProductService.PostProduct();
                    break;

                case ProductOptions.ListProducts:
                    await ProductService.GetProducts();
                    break;

                case ProductOptions.GetProductById:
                    await ProductService.GetProduct();
                    break;

                case ProductOptions.HideShowProduct:
                    await ProductService.HideShowProduct();
                    break;

                case ProductOptions.BackToMainMenu:
                    wantToGoBack = true;
                    break;
            }

            if (!wantToGoBack)
            {
                WaitForKey();
            }
        }
    }

    public static async Task ShowSaleMenu()
    {
        bool wantToGoBack = false;

        while (!wantToGoBack)
        {
            Console.Clear();
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<SaleOptions>()
                    .Title("Sale Menu")
                    .UseConverter(PrintSaleMenu)
                    .AddChoices(Enum.GetValues<SaleOptions>())
            );

            switch (choice)
            {
                case SaleOptions.CreateSale:
                    await SaleService.PostSale();
                    break;

                case SaleOptions.ListSales:
                    await SaleService.GetSales();
                    break;

                case SaleOptions.GetSaleById:
                    await SaleService.GetSale();
                    break;

                case SaleOptions.BackToMainMenu:
                    wantToGoBack = true;
                    break;
            }

            if (!wantToGoBack)
            {
                WaitForKey();
            }
        }
    }

    private static string PrintMainMenu(MenuOptions choice) => choice switch
    {
        MenuOptions.Categories => "Categories",
        MenuOptions.Products => "Products",
        MenuOptions.Sales => "Sales",
        MenuOptions.Exit => "Exit",
        _ => "Unknown"
    };

    private static string PrintCategoryMenu(CategoryOptions choice) => choice switch
    {
        CategoryOptions.CreateCategory => "Create category",
        CategoryOptions.GetCategoryById => "Get category by ID",
        CategoryOptions.HideShowCategory => "Hide/Show category",
        CategoryOptions.ListCategories => "List categories",
        CategoryOptions.BackToMainMenu => "Back to main menu",
        _ => "Unknown"
    };

    private static string PrintProductMenu(ProductOptions choice) => choice switch
    {
        ProductOptions.CreateProduct => "Create product",
        ProductOptions.GetProductById => "Get product by ID",
        ProductOptions.HideShowProduct => "Hide/Show product",
        ProductOptions.ListProducts => "List products",
        ProductOptions.BackToMainMenu => "Back to main menu",
        _ => "Unknown"
    };

    private static string PrintSaleMenu(SaleOptions choice) => choice switch
    {
        SaleOptions.CreateSale => "Create sale",
        SaleOptions.GetSaleById => "Get sale by ID",
        SaleOptions.ListSales => "List sales",
        SaleOptions.BackToMainMenu => "Back to main menu",
        _ => "Unknown"
    };

    public static void WaitForKey()
    {
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}