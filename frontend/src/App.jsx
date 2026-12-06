
import { useEffect, useState } from "react";
import "./App.css";

const API_BASE_URL = "https://localhost:7021/api";
function getLocalDate() {
    const now = new Date();
    const year = now.getFullYear();
    const month = String(now.getMonth() + 1).padStart(2, "0");
    const day = String(now.getDate()).padStart(2, "0");
    return `${year}-${month}-${day}`;
}

const today = getLocalDate();

async function apiRequest(endpoint, method = "GET", data = null) {
    const token = sessionStorage.getItem("profitguard_token");

    const options = {
        method,
        headers: {
            "Content-Type": "application/json",
            ...(token ? { Authorization: `Bearer ${token}` } : {})
        }
    };

    if (data !== null) {
        options.body = JSON.stringify(data);
    }

    const response = await fetch(`${API_BASE_URL}/${endpoint}`, options);

    if (!response.ok) {
        const errorText = await response.text();
        let message = errorText || `Request failed: ${response.status}`;

        try {
            const problem = JSON.parse(errorText);
            message =
                problem.detail ||
                problem.title ||
                problem.message ||
                (problem.errors && JSON.stringify(problem.errors)) ||
                message;
        } catch {
            // Keep original response text.
        }

        throw new Error(message);
    }

    if (response.status === 204) return null;

    const responseText = await response.text();

    if (!responseText) return null;

    try {
        return JSON.parse(responseText);
    } catch {
        return responseText;
    }
}

function App() {
    const [active, setActive] = useState("Dashboard");
    const [token, setToken] = useState(
    () => sessionStorage.getItem("profitguard_token")
);

const [authMode, setAuthMode] = useState("login");
const [authLoading, setAuthLoading] = useState(false);

const [authForm, setAuthForm] = useState({
    ownerName: "",
    businessName: "",
    email: "",
    password: ""
});
    const [summary, setSummary] = useState(null);
    const [products, setProducts] = useState([]);
    const [categories, setCategories] = useState([]);
    const [suppliers, setSuppliers] = useState([]);
    const [expenses, setExpenses] = useState([]);
    const [sales, setSales] = useState([]);
    const [purchases, setPurchases] = useState([]);

    const [search, setSearch] = useState("");
    const [message, setMessage] = useState("");
    const [error, setError] = useState("");
    const [loading, setLoading] = useState(false);

    const [showForm, setShowForm] = useState(false);
    const [editingId, setEditingId] = useState(null);
    const [form, setForm] = useState({});
    const [items, setItems] = useState([
        { productId: "", quantity: 1, price: 0 }
    ]);

    const [reportData, setReportData] = useState(null);
    const [reportType, setReportType] = useState("product-profit");
    const [startDate, setStartDate] = useState(today);
    const [endDate, setEndDate] = useState(today);
    const [reportYear, setReportYear] = useState(new Date().getFullYear());

    const [paymentPurchaseId, setPaymentPurchaseId] = useState("");
    const [paymentHistory, setPaymentHistory] = useState([]);

    const [leakageData, setLeakageData] = useState(null);
    const [minimumAmount, setMinimumAmount] = useState(10000);
    const [inventoryProductId, setInventoryProductId] = useState("");
    const [actualQuantity, setActualQuantity] = useState("");

    const menu = [
        "Dashboard",
        "Products",
        "Categories",
        "Sales / Income",
        "Expenses",
        "Suppliers",
        "Purchases",
        "Supplier Payments",
        "Transactions",
        "Reports",
        "Leakage Detection",
        "Settings"
    ];

    function notify(text) {
        setMessage(text);
        setError("");
    }

    function showError(err) {
        console.error(err);
        setError(err.message || "Something went wrong.");
        setMessage("");
    }

    async function loadDashboard() {
        const data = await apiRequest("ProfitAnalysis/summary");
        setSummary(data);
    }

    async function loadProducts() {
        const data = await apiRequest("Products");
        setProducts(Array.isArray(data) ? data : []);
    }

    async function loadCategories() {
        const data = await apiRequest("Categories");
        setCategories(Array.isArray(data) ? data : []);
    }

    async function loadSuppliers() {
        const data = await apiRequest("Suppliers");
        setSuppliers(Array.isArray(data) ? data : []);
    }

    async function loadExpenses() {
        const data = await apiRequest("Expenses");
        setExpenses(Array.isArray(data) ? data : []);
    }

    async function loadSales() {
        const data = await apiRequest("Sales");
        setSales(Array.isArray(data) ? data : []);
    }

    async function loadPurchases() {
        const data = await apiRequest("Purchases");
        setPurchases(Array.isArray(data) ? data : []);
    }

    async function loadAll() {
        setLoading(true);
        setError("");

        try {
            await Promise.all([
                loadDashboard(),
                loadProducts(),
                loadCategories(),
                loadSuppliers(),
                loadExpenses(),
                loadSales(),
                loadPurchases()
            ]);
        } catch (err) {
            showError(err);
        } finally {
            setLoading(false);
        }
    }

    useEffect(() => {
    if (token) {
        loadAll();
    }
}, [token]);

    useEffect(() => {
        setSearch("");
        setShowForm(false);
        setEditingId(null);
        setReportData(null);
        setLeakageData(null);
        setPaymentHistory([]);
        setMessage("");
        setError("");
    }, [active]);

    function openForm(data = {}) {
        setForm(data);
        setEditingId(data.id || null);
        setItems(data.items || [
            { productId: "", quantity: 1, price: 0 }
        ]);
        setShowForm(true);
        setMessage("");
        setError("");
    }

    function closeForm() {
        setShowForm(false);
        setEditingId(null);
        setForm({});
    }

    function changeForm(e) {
        const { name, value } = e.target;
        setForm(prev => ({ ...prev, [name]: value }));
    }

    function changeItem(index, field, value) {
        setItems(prev =>
            prev.map((item, i) =>
                i === index ? { ...item, [field]: value } : item
            )
        );
    }

    function addItem() {
        setItems(prev => [
            ...prev,
            { productId: "", quantity: 1, price: 0 }
        ]);
    }

    function removeItem(index) {
        setItems(prev => prev.filter((_, i) => i !== index));
    }

    async function saveRecord(endpoint, data, id = null) {
        try {
            setLoading(true);

            await apiRequest(
                id ? `${endpoint}/${id}` : endpoint,
                id ? "PUT" : "POST",
                data
            );

            notify(id ? "Record updated successfully." : "Record added successfully.");
            closeForm();
            await refreshModule();
        } catch (err) {
            showError(err);
        } finally {
            setLoading(false);
        }
    }

    async function deleteRecord(endpoint, id) {
        if (!window.confirm("Are you sure you want to delete this record?")) {
            return;
        }

        try {
            setLoading(true);
            await apiRequest(`${endpoint}/${id}`, "DELETE");
            notify("Record deleted successfully.");
            await refreshModule();
        } catch (err) {
            showError(err);
        } finally {
            setLoading(false);
        }
    }

   
async function refreshModule() {
    try {
        await Promise.all([
            loadDashboard(),
            loadProducts(),
            loadCategories(),
            loadSuppliers(),
            loadExpenses(),
            loadSales(),
            loadPurchases()
        ]);
    } catch (err) {
        showError(err);
    }
}


    function money(value) {
        return "Rs. " + Number(value || 0).toLocaleString("en-PK", {
            minimumFractionDigits: 2,
            maximumFractionDigits: 2
        });
    }

    function filtered(data, fields) {
        return data.filter(item =>
            fields.some(field =>
                String(item[field] ?? "")
                    .toLowerCase()
                    .includes(search.toLowerCase())
            )
        );
    }

    // PRODUCTS

    function productForm(data = {}) {
        openForm({
            productName: data.productName || "",
            sku: data.sku || "",
            purchasePrice: data.purchasePrice ?? "",
            sellingPrice: data.sellingPrice ?? "",
            stockQuantity: data.stockQuantity ?? "",
            categoryId: data.categoryId || ""
        });
        setEditingId(data.productId || null);
    }

    async function saveProduct(e) {
        e.preventDefault();

        await saveRecord("Products", {
            productName: form.productName,
            sku: form.sku,
            purchasePrice: Number(form.purchasePrice),
            sellingPrice: Number(form.sellingPrice),
            stockQuantity: Number(form.stockQuantity),
            categoryId: form.categoryId ? Number(form.categoryId) : null
        }, editingId);
    }

    // CATEGORIES

    function categoryForm(data = {}) {
        openForm({
            categoryName: data.categoryName || "",
            description: data.description || ""
        });
        setEditingId(data.categoryId || null);
    }

    async function saveCategory(e) {
        e.preventDefault();

        await saveRecord("Categories", {
            categoryName: form.categoryName,
            description: form.description
        }, editingId);
    }

    // EXPENSES

    function expenseForm(data = {}) {
        openForm({
            expenseTitle: data.expenseTitle || "",
            expenseCategory: data.expenseCategory || "",
            description: data.description || "",
            expenseDate: data.expenseDate
                ? data.expenseDate.slice(0, 10) : today,
            amount: data.amount ?? "",
            paymentMethod: data.paymentMethod || ""
        });
        setEditingId(data.expenseId || null);
    }

    async function saveExpense(e) {
        e.preventDefault();

        await saveRecord("Expenses", {
            expenseTitle: form.expenseTitle,
            expenseCategory: form.expenseCategory,
            description: form.description,
            expenseDate: new Date(form.expenseDate).toISOString(),
            amount: Number(form.amount),
            paymentMethod: form.paymentMethod
        }, editingId);
    }

    // SUPPLIERS

    function supplierForm(data = {}) {
        openForm({
            supplierName: data.supplierName || "",
            contactPerson: data.contactPerson || "",
            contactNumber: data.contactNumber || "",
            email: data.email || "",
            address: data.address || ""
        });
        setEditingId(data.supplierId || null);
    }

    async function saveSupplier(e) {
        e.preventDefault();

        await saveRecord("Suppliers", {
            supplierName: form.supplierName,
            contactPerson: form.contactPerson,
            contactNumber: form.contactNumber,
            email: form.email,
            address: form.address
        }, editingId);
    }

    // SALES

    function saleForm(data = {}) {
        openForm({
            saleDate: data.saleDate
                ? data.saleDate.slice(0, 10) : today
        });

        setItems(data.items?.map(item => ({
            productId: item.productId,
            quantity: item.quantity,
            price: item.sellingPrice
        })) || [{ productId: "", quantity: 1, price: 0 }]);

        setEditingId(data.saleId || null);
    }

    async function saveSale(e) {
        e.preventDefault();

        if (items.length === 0 || items.some(item => !item.productId || Number(item.quantity) <= 0 || Number(item.price) <= 0)) {
            showError(new Error("Add at least one product with a valid quantity and price."));
            return;
        }

        const data = {
            saleDate: new Date(form.saleDate).toISOString(),
            items: items.map(item => ({
                productId: Number(item.productId),
                quantity: Number(item.quantity),
                sellingPrice: Number(item.price)
            }))
        };

        await saveRecord("Sales", data, editingId);
    }

    // PURCHASES

    function purchaseForm(data = {}) {
        openForm({
            supplierId: data.supplierId || "",
            purchaseDate: data.purchaseDate
                ? data.purchaseDate.slice(0, 10) : today,
            dueDate: data.dueDate
                ? data.dueDate.slice(0, 10) : "",
            paidAmount: data.paidAmount ?? 0,
            paymentMethod: ""
        });

        setItems(data.items?.map(item => ({
            productId: item.productId,
            quantity: item.quantity,
            price: item.purchasePrice
        })) || [{ productId: "", quantity: 1, price: 0 }]);

        setEditingId(data.purchaseId || null);
    }

    async function savePurchase(e) {
        e.preventDefault();

        if (items.length === 0 || items.some(item => !item.productId || Number(item.quantity) <= 0 || Number(item.price) <= 0)) {
            showError(new Error("Add at least one product with a valid quantity and price."));
            return;
        }

        const itemList = items.map(item => ({
            productId: Number(item.productId),
            quantity: Number(item.quantity),
            purchasePrice: Number(item.price)
        }));

        let data;

        if (editingId) {
            data = {
                supplierId: Number(form.supplierId),
                purchaseDate: new Date(form.purchaseDate).toISOString(),
                dueDate: form.dueDate
                    ? new Date(form.dueDate).toISOString() : null,
                items: itemList
            };
        } else {
            data = {
                supplierId: Number(form.supplierId),
                purchaseDate: new Date(form.purchaseDate).toISOString(),
                dueDate: form.dueDate
                    ? new Date(form.dueDate).toISOString() : null,
                paidAmount: Number(form.paidAmount),
                paymentMethod: form.paymentMethod,
                items: itemList
            };
        }

        await saveRecord("Purchases", data, editingId);
    }

    // SUPPLIER PAYMENTS

    async function makePayment(e) {
        e.preventDefault();

        try {
            setLoading(true);

            await apiRequest(
                `Purchases/MakePayment/${form.purchaseId}`,
                "POST",
                {
                    amountPaid: Number(form.amountPaid),
                    paymentDate: form.paymentDate,
                    paymentMethod: form.paymentMethod,
                    notes: form.notes || ""
                }
            );

            notify("Payment recorded successfully.");
            setShowForm(false);
            setForm({});

            await loadPurchases();
            await loadDashboard();
        } catch (err) {
            showError(err);
        } finally {
            setLoading(false);
        }
    }

    async function loadPaymentHistory(id) {
        try {
            setPaymentPurchaseId(id);

            const data = await apiRequest(
                `Purchases/PaymentHistory/${id}`
            );

            setPaymentHistory(Array.isArray(data) ? data : []);
        } catch (err) {
            showError(err);
        }
    }

    // REPORTS

    async function loadReport() {
        try {
            setLoading(true);
            setError("");

            let endpoint = "";

            if (reportType === "summary") {
                endpoint = "ProfitAnalysis/summary";
            } else if (reportType === "product-profit") {
                endpoint = "ProfitAnalysis/product-profit";
            } else if (reportType === "low-margin") {
                endpoint = "ProfitAnalysis/low-margin?threshold=10";
            } else if (reportType === "date-wise") {
                endpoint = `ProfitAnalysis/DateWiseSummary?startDate=${startDate}&endDate=${endDate}`;
            } else if (reportType === "monthly") {
                endpoint = `ProfitAnalysis/MonthlySummary/${reportYear}`;
            } else if (reportType === "margin-changes") {
                endpoint = `ProfitAnalysis/ProfitMarginChanges/${reportYear}?changeThreshold=10`;
            }

            const data = await apiRequest(endpoint);
            setReportData(data);
        } catch (err) {
            showError(err);
        } finally {
            setLoading(false);
        }
    }

    // LEAKAGE DETECTION

   
async function loadLeakage(endpoint) {
    try {
        setLoading(true);
        setError("");
        setMessage("");

        console.log("Calling leakage API:", endpoint);

        const data = await apiRequest(endpoint);

        console.log("Leakage API response:", data);

        setLeakageData(data);
        notify("Leakage check completed successfully.");
    } catch (err) {
        showError(err);
    } finally {
        setLoading(false);
    }
}

    async function checkInventory(e) {
        e.preventDefault();

        try {
            await apiRequest(
                "LeakageDetection/inventory-discrepancy",
                "PUT",
                {
                    productId: Number(inventoryProductId),
                    actualQuantity: Number(actualQuantity)
                }
            );

            notify("Inventory discrepancy submitted.");
            setInventoryProductId("");
            setActualQuantity("");
        } catch (err) {
            showError(err);
        }
    }

    // SHARED FORM INPUTS

    function field(label, name, type = "text", required = true) {
        return (
            <label className="form-field" key={name}>
                {label}
                <input
                    name={name}
                    type={type}
                    value={form[name] ?? ""}
                    onChange={changeForm}
                    required={required}
                    step={type === "number" ? "any" : undefined}
                />
            </label>
        );
    }

    function selectField(label, name, options) {
        return (
            <label className="form-field" key={name}>
                {label}
                <select
                    name={name}
                    value={form[name] ?? ""}
                    onChange={changeForm}
                    required
                >
                    <option value="">Select {label}</option>
                    {options.map(option => (
                        <option key={option.value} value={option.value}>
                            {option.label}
                        </option>
                    ))}
                </select>
            </label>
        );
    }

    function itemFields(priceLabel) {
        return (
            <div className="items-section">
                <h3>Products</h3>

                {items.map((item, index) => (
                    <div className="item-row" key={index}>
                        <label className="form-field">
                            Product
                            <select
                                value={item.productId}
                                onChange={e =>
                                    changeItem(index, "productId", e.target.value)
                                }
                                required
                            >
                                <option value="">Select product</option>
                                {products.map(product => (
                                    <option
                                        key={product.productId}
                                        value={product.productId}
                                    >
                                        {product.productName} - {product.sku}
                                    </option>
                                ))}
                            </select>
                        </label>

                        <label className="form-field">
                            Quantity
                            <input
                                type="number"
                                min="1"
                                value={item.quantity}
                                onChange={e =>
                                    changeItem(index, "quantity", e.target.value)
                                }
                                required
                            />
                        </label>

                        <label className="form-field">
                            {priceLabel}
                            <input
                                type="number"
                                min="0.01"
                                step="any"
                                value={item.price}
                                onChange={e =>
                                    changeItem(index, "price", e.target.value)
                                }
                                required
                            />
                        </label>

                        {items.length > 1 && (
                            <button
                                type="button"
                                className="delete-btn"
                                onClick={() => removeItem(index)}
                            >
                                Remove
                            </button>
                        )}
                    </div>
                ))}

                <button
                    type="button"
                    className="secondary-btn"
                    onClick={addItem}
                >
                    + Add Another Product
                </button>
            </div>
        );
    }

    function formButtons() {
        return (
            <div className="form-buttons">
                <button
                    type="submit"
                    className="primary-btn"
                    disabled={loading}
                >
                    {editingId ? "Update" : "Save"}
                </button>

                <button
                    type="button"
                    className="secondary-btn"
                    onClick={closeForm}
                >
                    Cancel
                </button>
            </div>
        );
    }

    function table(headers, rows) {
        return (
            <div className="table-wrapper">
                <table>
                    <thead>
                        <tr>
                            {headers.map(header => (
                                <th key={header}>{header}</th>
                            ))}
                        </tr>
                    </thead>

                    <tbody>
                        {rows.length === 0 ? (
                            <tr>
                                <td colSpan={headers.length}>
                                    No records found.
                                </td>
                            </tr>
                        ) : (
                            rows.map((row, index) => (
                                <tr key={index}>{row}</tr>
                            ))
                        )}
                    </tbody>
                </table>
            </div>
        );
    }

    function searchBox() {
        return (
            <input
                className="search-input"
                placeholder="Search..."
                value={search}
                onChange={e => setSearch(e.target.value)}
            />
        );
    }

    // DASHBOARD PAGE

    function dashboardPage() {
        const cards = [
            ["Total Sales Revenue", summary?.totalSalesRevenue],
            ["Cost of Goods Sold", summary?.costOfGoodsSold],
            ["Gross Profit", summary?.grossProfit],
            ["Operating Expenses", summary?.totalOperationalExpenses],
            ["Net Profit", summary?.netProfit],
            ["Gross Profit Margin", `${Number(summary?.grossProfitMargin || 0).toFixed(2)}%`],
            ["Net Profit Margin", `${Number(summary?.netProfitMargin || 0).toFixed(2)}%`]
        ];

        return (
            <>
                <div className="dashboard-cards">
                    {cards.map(([title, value]) => (
                        <div className="dashboard-card" key={title}>
                            <h3>{title}</h3>
                            <h2>
                                {value === undefined
                                    ? "Loading..."
                                    : typeof value === "number"
                                        ? money(value)
                                        : value}
                            </h2>
                        </div>
                    ))}
                </div>

                <div className="dashboard-card">
                    <h3>Inventory Overview</h3>
                    <p>Total Products: {products.length}</p>
                    <p>Total Categories: {categories.length}</p>
                    <p>Total Suppliers: {suppliers.length}</p>
                    <p>Total Sales Records: {sales.length}</p>
                    <p>Total Purchases: {purchases.length}</p>
                </div>
            </>
        );
    }

    // PRODUCTS PAGE

    function productsPage() {
        const data = filtered(products, ["productName", "sku"]);

        return (
            <>
                <div className="page-heading">
                    <h1>Products</h1>
                    <button
                        className="primary-btn"
                        onClick={() => productForm()}
                    >
                        + Add Product
                    </button>
                </div>

                {searchBox()}

                {showForm && active === "Products" && (
                    <form className="data-form" onSubmit={saveProduct}>
                        <h2>{editingId ? "Edit Product" : "Add Product"}</h2>
                        {field("Product Name", "productName")}
                        {field("SKU", "sku")}
                        {field("Purchase Price", "purchasePrice", "number")}
                        {field("Selling Price", "sellingPrice", "number")}
                        {field("Stock Quantity", "stockQuantity", "number")}

                        {selectField(
                            "Category",
                            "categoryId",
                            categories.map(c => ({
                                value: c.categoryId,
                                label: c.categoryName
                            }))
                        )}

                        {formButtons()}
                    </form>
                )}

                {table(
                    [
                        "ID", "Product", "SKU", "Category",
                        "Purchase Price", "Selling Price", "Stock", "Actions"
                    ],
                    data.map((p, index) => (
                        <>
                            <td>{index + 1}</td>
                            <td>{p.productName}</td>
                            <td>{p.sku}</td>
                            <td>{p.categoryName || "-"}</td>
                            <td>{money(p.purchasePrice)}</td>
                            <td>{money(p.sellingPrice)}</td>
                            <td>{p.stockQuantity}</td>
                            <td>
                                <button
                                    className="edit-btn"
                                    onClick={() => productForm(p)}
                                >
                                    Edit
                                </button>
                                <button
                                    className="delete-btn"
                                    onClick={() => deleteRecord("Products", p.productId)}
>
                                    Delete
                                </button>
                            </td>
                        </>
                    ))
                )}
            </>
        );
    }

    // CATEGORIES PAGE

    function categoriesPage() {
        const data = filtered(categories, ["categoryName", "description"]);

        return (
            <>
                <div className="page-heading">
                    <h1>Categories</h1>
                    <button
                        className="primary-btn"
                        onClick={() => categoryForm()}
                    >
                        + Add Category
                    </button>
                </div>

                {searchBox()}

                {showForm && active === "Categories" && (
                    <form className="data-form" onSubmit={saveCategory}>
                        <h2>{editingId ? "Edit Category" : "Add Category"}</h2>
                        {field("Category Name", "categoryName")}
                        {field("Description", "description", "text", false)}
                        {formButtons()}
                    </form>
                )}

                {table(
                    ["ID", "Category Name", "Description", "Actions"],
                    data.map((c, index) => (
                        <>
                            <td>{index + 1}</td>
                            <td>{c.categoryName}</td>
                            <td>{c.description}</td>
                            <td>
                                <button
                                    className="edit-btn"
                                    onClick={() => categoryForm(c)}
                                >
                                    Edit
                                </button>
                                <button
                                    className="delete-btn"
                                    onClick={() => deleteRecord("Categories", c.categoryId)}
                                >
                                    Delete
                                </button>
                            </td>
                        </>
                    ))
                )}
            </>
        );
    }

    // EXPENSES PAGE

    function expensesPage() {
        const data = filtered(expenses, ["expenseTitle", "expenseCategory"]);

        return (
            <>
                <div className="page-heading">
                    <h1>Expenses</h1>
                    <button
                        className="primary-btn"
                        onClick={() => expenseForm()}
                    >
                        + Add Expense
                    </button>
                </div>

                {searchBox()}

                {showForm && active === "Expenses" && (
                    <form className="data-form" onSubmit={saveExpense}>
                        <h2>{editingId ? "Edit Expense" : "Add Expense"}</h2>
                        {field("Expense Title", "expenseTitle")}
                        {field("Expense Category", "expenseCategory")}
                        {field("Description", "description", "text", false)}
                        {field("Expense Date", "expenseDate", "date")}
                        {field("Amount", "amount", "number")}
                        {field("Payment Method", "paymentMethod", "text", false)}
                        {formButtons()}
                    </form>
                )}

                {table(
                    [
                        "ID", "Title", "Category", "Date",
                        "Amount", "Payment Method", "Actions"
                    ],
                    data.map((e, index) => (
                        <>
                            <td>{index + 1}</td>
                            <td>{e.expenseTitle}</td>
                            <td>{e.expenseCategory}</td>
                            <td>{e.expenseDate?.slice(0, 10)}</td>
                            <td>{money(e.amount)}</td>
                            <td>{e.paymentMethod}</td>
                            <td>
                                <button
                                    className="edit-btn"
                                    onClick={() => expenseForm(e)}
                                >
                                    Edit
                                </button>
                                <button
                                    className="delete-btn"
                                    onClick={() => deleteRecord("Expenses", e.expenseId)}
                                >
                                    Delete
                                </button>
                            </td>
                        </>
                    ))
                )}
            </>
        );
    }

    // SUPPLIERS PAGE

    function suppliersPage() {
        const data = filtered(suppliers, [
            "supplierName", "contactPerson", "contactNumber", "email"
        ]);

        return (
            <>
                <div className="page-heading">
                    <h1>Suppliers</h1>
                    <button
                        className="primary-btn"
                        onClick={() => supplierForm()}
                    >
                        + Add Supplier
                    </button>
                </div>

                {searchBox()}

                {showForm && active === "Suppliers" && (
                    <form className="data-form" onSubmit={saveSupplier}>
                        <h2>{editingId ? "Edit Supplier" : "Add Supplier"}</h2>
                        {field("Supplier Name", "supplierName")}
                        {field("Contact Person", "contactPerson")}
                        {field("Contact Number", "contactNumber")}
                        {field("Email", "email", "email", false)}
                        {field("Address", "address", "text", false)}
                        {formButtons()}
                    </form>
                )}

                {table(
                    [
                        "ID", "Supplier", "Contact Person",
                        "Number", "Email", "Address", "Actions"
                    ],
                    data.map((s, index) => (
                        <>
                            <td>{index + 1}</td>
                            <td>{s.supplierName}</td>
                            <td>{s.contactPerson}</td>
                            <td>{s.contactNumber}</td>
                            <td>{s.email}</td>
                            <td>{s.address}</td>
                            <td>
                                <button
                                    className="edit-btn"
                                    onClick={() => supplierForm(s)}
                                >
                                    Edit
                                </button>
                                <button
                                    className="delete-btn"
                                    onClick={() => deleteRecord("Suppliers", s.supplierId)}
                                >
                                    Delete
                                </button>
                            </td>
                        </>
                    ))
                )}
            </>
        );
    }

    // SALES PAGE

    function salesPage() {
        const data = filtered(sales, ["saleId", "saleDate"]);

        return (
            <>
                <div className="page-heading">
                    <h1>Sales / Income</h1>
                    <button
                        className="primary-btn"
                        onClick={() => saleForm()}
                    >
                        + Add Sale
                    </button>
                </div>

                {searchBox()}

                {showForm && active === "Sales / Income" && (
                    <form className="data-form" onSubmit={saveSale}>
                        <h2>{editingId ? "Edit Sale" : "Add Sale"}</h2>
                        {field("Sale Date", "saleDate", "date")}
                        {itemFields("Selling Price")}
                        {formButtons()}
                    </form>
                )}

                {table(
                    ["Sale ID", "Date", "Total Amount", "Products", "Actions"],
                    data.map((s, index) => (
                        <>
                            <td>{index + 1}</td>
                            <td>{s.saleDate?.slice(0, 10)}</td>
                            <td>{money(s.totalAmount)}</td>
                            <td>{s.items?.length || 0}</td>
                            <td>
                                <button
                                    className="edit-btn"
                                    onClick={() => saleForm(s)}
                                >
                                    Edit
                                </button>
                                <button
                                    className="delete-btn"
                                    onClick={() => deleteRecord("Sales", s.saleId)}
                                >
                                    Delete
                                </button>
                            </td>
                        </>
                    ))
                )}
            </>
        );
    }

    // PURCHASES PAGE

    function purchasesPage() {
        const data = filtered(purchases, ["supplierName", "paymentStatus"]);

        return (
            <>
                <div className="page-heading">
                    <h1>Purchases</h1>
                    <button
                        className="primary-btn"
                        onClick={() => purchaseForm()}
                    >
                        + Add Purchase
                    </button>
                </div>

                {searchBox()}

                {showForm && active === "Purchases" && (
                    <form className="data-form" onSubmit={savePurchase}>
                        <h2>{editingId ? "Edit Purchase" : "Add Purchase"}</h2>

                        {selectField(
                            "Supplier",
                            "supplierId",
                            suppliers.map(s => ({
                                value: s.supplierId,
                                label: s.supplierName
                            }))
                        )}

                        {field("Purchase Date", "purchaseDate", "date")}
                        {field("Due Date", "dueDate", "date", false)}

                        {!editingId && (
                            <>
                                {field("Paid Amount", "paidAmount", "number")}
                                {field("Payment Method", "paymentMethod", "text", false)}
                            </>
                        )}

                        {itemFields("Purchase Price")}
                        {formButtons()}
                    </form>
                )}

                {table(
                    [
                        "ID", "Supplier", "Date", "Total Amount",
                        "Paid Amount", "Outstanding", "Status", "Actions"
                    ],
                    data.map((p, index) => (
                        <>
                            <td>{index + 1}</td>
                            <td>{p.supplierName}</td>
                            <td>{p.purchaseDate?.slice(0, 10)}</td>
                            <td>{money(p.totalAmount)}</td>
                            <td>{money(p.paidAmount)}</td>
                            <td>{money(p.outstandingAmount)}</td>
                            <td>{p.paymentStatus}</td>
                            <td>
                                <button
                                    className="edit-btn"
                                    onClick={() => purchaseForm(p)}
                                >
                                    Edit
                                </button>
                                <button
                                    className="secondary-btn"
                                    onClick={() => loadPaymentHistory(p.purchaseId)}
                                >
                                    History
                                </button>
                                <button
                                    className="delete-btn"
                                    onClick={() => deleteRecord("Purchases", p.purchaseId)}
                                >
                                    Delete
                                </button>
                            </td>
                        </>
                    ))
                )}

                {paymentHistory.length > 0 && (
                    <div className="dashboard-card">
                        <h3>Payment History - Purchase {paymentPurchaseId}</h3>

                        {table(
                            ["Amount Paid", "Date", "Method", "Notes"],
                            paymentHistory.map(p => (
                                <>
                                    <td>{money(p.amountPaid)}</td>
                                    <td>{p.paymentDate?.slice(0, 10)}</td>
                                    <td>{p.paymentMethod}</td>
                                    <td>{p.notes}</td>
                                </>
                            ))
                        )}
                    </div>
                )}
            </>
        );
    }

    // SUPPLIER PAYMENTS PAGE

    function paymentsPage() {
        return (
            <>
                <div className="page-heading">
                    <div>
                        <h1>Supplier Payments</h1>
                        <p>Record and manage supplier payments.</p>
                    </div>
                </div>

                <div className="dashboard-card">
                    <h3>Record Supplier Payment</h3>

                    <form className="data-form" onSubmit={makePayment}>
                        {selectField(
                            "Purchase",
                            "purchaseId",
                            purchases.map(p => ({
                                value: p.purchaseId,
                                label: `Purchase #${p.purchaseId} - ${p.supplierName}`
                            }))
                        )}

                        <label className="form-field">
                            Amount Paid
                            <input
                                type="number"
                                min="0.01"
                                step="any"
                                name="amountPaid"
                                value={form.amountPaid || ""}
                                onChange={changeForm}
                                required
                            />
                        </label>

                        <label className="form-field">
                            Payment Date
                            <input
                                type="date"
                                name="paymentDate"
                                value={form.paymentDate || today}
                                onChange={changeForm}
                                required
                            />
                        </label>

                        <label className="form-field">
                            Payment Method
                            <input
                                type="text"
                                name="paymentMethod"
                                value={form.paymentMethod || ""}
                                onChange={changeForm}
                                placeholder="Cash, Bank Transfer, etc."
                                required
                            />
                        </label>

                        <label className="form-field">
                            Notes
                            <input
                                type="text"
                                name="notes"
                                value={form.notes || ""}
                                onChange={changeForm}
                                placeholder="Optional notes"
                            />
                        </label>

                        <button
                            className="primary-btn"
                            type="submit"
                            disabled={!form.purchaseId || loading}
                        >
                            {loading ? "Saving..." : "Record Payment"}
                        </button>
                    </form>
                </div>
            </>
        );
    }

    // TRANSACTIONS PAGE - ADDED

    function transactionsPage() {
        return (
            <>
                <div className="page-heading">
                    <div>
                        <h1>Transactions</h1>
                        <p>View your sales and purchase transactions.</p>
                    </div>

                    <button
                        className="secondary-btn"
                        onClick={refreshModule}
                        disabled={loading}
                    >
                        Refresh
                    </button>
                </div>

                <div className="dashboard-card">
                    <h3>Sales Transactions</h3>

                    {table(
                        ["Sale ID", "Date", "Total Amount", "Products"],
                        sales.map((s, index) => (
                            <>
                                <td>{index + 1}</td>
                                <td>{s.saleDate?.slice(0, 10)}</td>
                                <td>{money(s.totalAmount)}</td>
                                <td>{s.items?.length || 0}</td>
                            </>
                        ))
                    )}
                </div>

                <div className="dashboard-card">
                    <h3>Purchase Transactions</h3>

                    {table(
                        [
                            "Purchase ID", "Supplier", "Date",
                            "Total Amount", "Paid Amount", "Status"
                        ],
                        purchases.map((p, index) => (
                            <>
                                <td>{index + 1}</td>
                                <td>{p.supplierName || "-"}</td>
                                <td>{p.purchaseDate?.slice(0, 10)}</td>
                                <td>{money(p.totalAmount)}</td>
                                <td>{money(p.paidAmount)}</td>
                                <td>{p.paymentStatus || "-"}</td>
                            </>
                        ))
                    )}
                </div>
            </>
        );
    }

    // REPORTS PAGE

    function reportsPage() {
        return (
            <>
                <div className="page-heading">
                    <h1>Reports</h1>
                </div>

                <div className="dashboard-card">
                    <label className="form-field">
                        Select Report
                        <select
                            value={reportType}
                            onChange={e => setReportType(e.target.value)}
                        >
                            <option value="summary">Profit Summary</option>
                            <option value="product-profit">Product Profit</option>
                            <option value="low-margin">Low Margin Products</option>
                            <option value="date-wise">Date Wise Summary</option>
                            <option value="monthly">Monthly Summary</option>
                            <option value="margin-changes">Profit Margin Changes</option>
                        </select>
                    </label>

                    {reportType === "date-wise" && (
                        <>
                            <label className="form-field">
                                Start Date
                                <input
                                    type="date"
                                    value={startDate}
                                    onChange={e => setStartDate(e.target.value)}
                                />
                            </label>

                            <label className="form-field">
                                End Date
                                <input
                                    type="date"
                                    value={endDate}
                                    onChange={e => setEndDate(e.target.value)}
                                />
                            </label>
                        </>
                    )}

                    {["monthly", "margin-changes"].includes(reportType) && (
                        <label className="form-field">
                            Year
                            <input
                                type="number"
                                value={reportYear}
                                onChange={e => setReportYear(e.target.value)}
                            />
                        </label>
                    )}

                    <button
                        className="primary-btn"
                        onClick={loadReport}
                        disabled={loading}
                    >
                        Generate Report
                    </button>
                </div>

                {reportData !== null && (
                    <div className="dashboard-card">
                        <h3>Report Result</h3>

                        {Array.isArray(reportData)
                            ? reportData.length === 0
                                ? <p>No report records found.</p>
                                : table(
                                    Object.keys(reportData[0]),
                                    reportData.map(row =>
                                        Object.values(row).map((value, index) => (
                                            <td key={index}>{String(value ?? "")}</td>
                                        ))
                                    )
                                )
                            : <pre>{JSON.stringify(reportData, null, 2)}</pre>
                        }
                    </div>
                )}
            </>
        );
    }

    // LEAKAGE DETECTION PAGE

    function leakagePage() {
        return (
            <>
                <div className="page-heading">
                    <h1>Leakage Detection</h1>
                </div>

                <div className="dashboard-card">
                    <h3>Available Checks</h3>

                    <div className="action-buttons">
                        <button
                            className="secondary-btn"
                            onClick={() => loadLeakage("LeakageDetection/below-cost-sales")}
                        >
                            Below Cost Sales
                        </button>

                        <button
                            className="secondary-btn"
                            onClick={() => loadLeakage("LeakageDetection/duplicate-expenses")}
                        >
                            Duplicate Expenses
                        </button>

                        <button
                            className="secondary-btn"
                            onClick={() => loadLeakage("LeakageDetection/overdue-supplier-payments")}
                        >
                            Overdue Supplier Payments
                        </button>

                        <button
                            className="secondary-btn"
                            onClick={() => loadLeakage(
                                `LeakageDetection/high-expenses?minimumAmount=${minimumAmount}`
                            )}
                        >
                            High Expenses
                        </button>

                        <button
                            className="secondary-btn"
                            onClick={() => loadLeakage(
                                `LeakageDetection/UnifiedReport?year=${reportYear}&minimumExpenseAmount=${minimumAmount}`
                            )}
                        >
                            Unified Report
                        </button>
                    </div>

                    <label className="form-field">
                        Minimum Expense Amount
                        <input
                            type="number"
                            value={minimumAmount}
                            onChange={e => setMinimumAmount(e.target.value)}
                        />
                    </label>

                    <label className="form-field">
                        Report Year
                        <input
                            type="number"
                            value={reportYear}
                            onChange={e => setReportYear(e.target.value)}
                        />
                    </label>
                </div>

                <div className="dashboard-card">
                    <h3>Inventory Discrepancy Check</h3>

                    <form className="data-form" onSubmit={checkInventory}>
                        <label className="form-field">
                            Product
                            <select
                                value={inventoryProductId}
                                onChange={e => setInventoryProductId(e.target.value)}
                                required
                            >
                                <option value="">Select product</option>

                                {products.map(p => (
                                    <option key={p.productId} value={p.productId}>
                                        {p.productName}
                                    </option>
                                ))}
                            </select>
                        </label>

                        <label className="form-field">
                            Actual Quantity
                            <input
                                type="number"
                                min="0"
                                value={actualQuantity}
                                onChange={e => setActualQuantity(e.target.value)}
                                required
                            />
                        </label>

                        <button
                            className="primary-btn"
                            type="submit"
                        >
                            Submit Check
                        </button>
                    </form>
                </div>

                {leakageData !== null && (
                    <div className="dashboard-card">
                        <h3>Detection Results</h3>
                        <pre>{JSON.stringify(leakageData, null, 2)}</pre>
                    </div>
                )}
            </>
        );
    }
async function testApiConnection() {
    try {
        setLoading(true);
        setError("");
        setMessage("");

        await apiRequest("ProfitAnalysis/summary");

        notify("API Connected Successfully!");
    } catch (err) {
        showError(err);
    } finally {
        setLoading(false);
    }
}
    // SETTINGS PAGE

    function settingsPage() {
    return (
        <>
            <div className="page-heading">
                <h1>Settings</h1>
            </div>

            <div className="dashboard-card">
                <h3>API Connection</h3>
                <p>API URL: {API_BASE_URL}</p>

                <button
                    className="secondary-btn"
                    onClick={testApiConnection}
                    disabled={loading}
                >
                    {loading ? "Testing..." : "Test / Refresh Connection"}
                </button>
            </div>
        </>
    );
}

async function handleAuthSubmit(e) {
    e.preventDefault();
    setAuthLoading(true);
    setError("");
    setMessage("");

    try {
        if (authMode === "register") {
            await apiRequest("Auth/register", "POST", {
                ownerName: authForm.ownerName.trim(),
                businessName: authForm.businessName.trim(),
                email: authForm.email.trim(),
                password: authForm.password
            });

            setAuthMode("login");
            setAuthForm({
                ownerName: "",
                businessName: "",
                email: authForm.email,
                password: ""
            });

            notify("Registration successful! Please log in.");
        } else {
            const result = await apiRequest("Auth/login", "POST", {
                email: authForm.email.trim(),
                password: authForm.password
            });

            if (!result?.token) {
                throw new Error("Login response did not contain a token.");
            }

            sessionStorage.setItem("profitguard_token", result.token);
            setToken(result.token);
            setAuthForm({
                ownerName: "",
                businessName: "",
                email: "",
                password: ""
            });
        }
    } catch (err) {
        showError(err);
    } finally {
        setAuthLoading(false);
    }
}

function logout() {
    sessionStorage.removeItem("profitguard_token");
    setToken(null);

    setSummary(null);
    setProducts([]);
    setCategories([]);
    setSuppliers([]);
    setExpenses([]);
    setSales([]);
    setPurchases([]);

    setReportData(null);
    setLeakageData(null);
    setPaymentHistory([]);
    setPaymentPurchaseId("");
    setShowForm(false);
    setEditingId(null);
    setForm({});
    setItems([{ productId: "", quantity: 1, price: 0 }]);

    setActive("Dashboard");
    setMessage("");
    setError("");
}
    // PAGE NAVIGATION

    function renderPage() {
        switch (active) {
            case "Dashboard":
                return dashboardPage();
            case "Products":
                return productsPage();
            case "Categories":
                return categoriesPage();
            case "Sales / Income":
                return salesPage();
            case "Expenses":
                return expensesPage();
            case "Suppliers":
                return suppliersPage();
            case "Purchases":
                return purchasesPage();
            case "Supplier Payments":
                return paymentsPage();
            case "Transactions":
                return transactionsPage();
            case "Reports":
                return reportsPage();
            case "Leakage Detection":
                return leakagePage();
            case "Settings":
                return settingsPage();
            default:
                return dashboardPage();
        }
    }

    const menuIcons = {
        "Dashboard": "▦",
        "Products": "□",
        "Categories": "▤",
        "Sales / Income": "↗",
        "Expenses": "↘",
        "Suppliers": "♙",
        "Purchases": "🛒",
        "Supplier Payments": "$",
        "Transactions": "⇄",
        "Reports": "▥",
        "Leakage Detection": "⌕",
        "Settings": "⚙"
    };


    // LOGIN AND REGISTER SCREEN
    if (!token) {
        return (
            <div className="auth-page">
                <div className="auth-shell">

                    <section className="auth-visual">
                        <div className="auth-decoration auth-decoration-one"></div>
                        <div className="auth-decoration auth-decoration-two"></div>

                        <div className="auth-brand">
                            <div className="auth-brand-mark">PG</div>
                            <span>ProfitGuard</span>
                        </div>

                        <div className="auth-visual-content">
                            <span className="auth-eyebrow">
                                BUSINESS MANAGEMENT SYSTEM
                            </span>

                            <h1>
                                Take control of
                                <br />
                                your business.
                            </h1>

                            <p>
                                Manage products, sales, expenses and profits
                                from one simple and organized platform.
                            </p>

                            <div className="auth-feature-list">
                                <div className="auth-feature">
                                    <span>✓</span>
                                    <p>Manage your business records</p>
                                </div>
                                <div className="auth-feature">
                                    <span>✓</span>
                                    <p>Track income and expenses</p>
                                </div>
                                <div className="auth-feature">
                                    <span>✓</span>
                                    <p>Keep your business data private</p>
                                </div>
                            </div>
                        </div>

                        <div className="auth-visual-footer">
                            <span>PROFITGUARD</span>
                            <span>Smarter Business Management</span>
                        </div>
                    </section>

                    <section className="auth-panel">
                        <div className="auth-panel-inner">

                            <div className="auth-mobile-brand">
                                <div className="auth-brand-mark">PG</div>
                                <span>ProfitGuard</span>
                            </div>

                            <div className="auth-heading">
                                <span className="auth-welcome">
                                    {authMode === "login" ? "WELCOME BACK" : "GET STARTED"}
                                </span>

                                <h2>
                                    {authMode === "login"
                                        ? "Sign in to your account"
                                        : "Create your account"}
                                </h2>

                                <p>
                                    {authMode === "login"
                                        ? "Enter your details to access your business."
                                        : "Set up your business account in a few steps."}
                                </p>
                            </div>

                            {error && (
                                <div className="auth-alert auth-error">
                                    {error}
                                </div>
                            )}

                            {message && (
                                <div className="auth-alert auth-success">
                                    {message}
                                </div>
                            )}

                            <form onSubmit={handleAuthSubmit} className="auth-form-modern">

                                {authMode === "register" && (
                                    <>
                                        <div className="auth-field">
                                            <label htmlFor="ownerName">Owner Name</label>
                                            <input
                                                id="ownerName"
                                                type="text"
                                                placeholder="Enter your full name"
                                                value={authForm.ownerName}
                                                onChange={e =>
                                                    setAuthForm({
                                                        ...authForm,
                                                        ownerName: e.target.value
                                                    })
                                                }
                                                required
                                            />
                                        </div>

                                        <div className="auth-field">
                                            <label htmlFor="businessName">Business Name</label>
                                            <input
                                                id="businessName"
                                                type="text"
                                                placeholder="Enter your business name"
                                                value={authForm.businessName}
                                                onChange={e =>
                                                    setAuthForm({
                                                        ...authForm,
                                                        businessName: e.target.value
                                                    })
                                                }
                                                required
                                            />
                                        </div>
                                    </>
                                )}

                                <div className="auth-field">
                                    <label htmlFor="authEmail">Email Address</label>
                                    <input
                                        id="authEmail"
                                        type="email"
                                        placeholder="name@example.com"
                                        value={authForm.email}
                                        onChange={e =>
                                            setAuthForm({
                                                ...authForm,
                                                email: e.target.value
                                            })
                                        }
                                        autoComplete="email"
                                        required
                                    />
                                </div>

                                <div className="auth-field">
                                    <label htmlFor="authPassword">Password</label>
                                    <input
                                        id="authPassword"
                                        type="password"
                                        placeholder="Enter your password"
                                        value={authForm.password}
                                        onChange={e =>
                                            setAuthForm({
                                                ...authForm,
                                                password: e.target.value
                                            })
                                        }
                                        autoComplete={
                                            authMode === "login"
                                                ? "current-password"
                                                : "new-password"
                                        }
                                        required
                                    />

                                    {authMode === "register" && (
                                        <small>
                                            At least 8 characters, including uppercase,
                                            lowercase, a number and a symbol.
                                        </small>
                                    )}
                                </div>

                                <button
                                    type="submit"
                                    className="auth-submit"
                                    disabled={authLoading}
                                >
                                    {authLoading
                                        ? "Please wait..."
                                        : authMode === "login"
                                            ? "Sign In"
                                            : "Create Account"}

                                    {!authLoading && <span>→</span>}
                                </button>
                            </form>

                            <div className="auth-divider">
                                <span>OR</span>
                            </div>

                            <div className="auth-toggle">
                                {authMode === "login"
                                    ? "Don't have an account?"
                                    : "Already have an account?"}

                                <button
                                    type="button"
                                    onClick={() => {
                                        setAuthMode(
                                            authMode === "login" ? "register" : "login"
                                        );
                                        setError("");
                                        setMessage("");
                                    }}
                                >
                                    {authMode === "login"
                                        ? "Create Account"
                                        : "Sign In"}
                                </button>
                            </div>

                            <p className="auth-security">
                                <span>🔒</span> Your business data is protected.
                            </p>
                        </div>
                    </section>

                </div>
            </div>
        );
    }

    // EXISTING DASHBOARD


// EXISTING DASHBOARD
return (
    <div className="app-container">

            <aside className="sidebar">
                <div className="logo">
                    <div className="logo-icon">P</div>

                    <div>
                        <h2>Profit Guard</h2>
                        <span>Business Management</span>
                    </div>
                </div>

                <div className="nav-label">MAIN MENU</div>

                <nav className="sidebar-nav">
                    {menu.map(item => (
                        <button
                            key={item}
                            className={
                                active === item
                                    ? "nav-item active"
                                    : "nav-item"
                            }
                            onClick={() => setActive(item)}
                        >
                            <span className="nav-icon">
                                {menuIcons[item]}
                            </span>

                            <span>{item}</span>

                            {active === item && (
                                <span className="active-indicator">●</span>
                            )}
                        </button>
                    ))}
                </nav>

                <div className="sidebar-footer">
                    <div className="footer-logo">PG</div>

                    <div>
                        <strong>Profit Guard</strong>
                        <span>Management System</span>
                    </div>
                </div>
            </aside>

            <main className="main-content">
                <header className="top-header">
                    <div>
                        <span className="breadcrumb">
                            Workspace / {active}
                        </span>

                        <h1>{active}</h1>
                        <p>Manage and monitor your business activities.</p>
                    </div>

                    <div className="header-actions">
                        <div className="date-display">
                            <span>Today</span>

                            <strong>
                                {new Date().toLocaleDateString("en-PK", {
                                    day: "2-digit",
                                    month: "short",
                                    year: "numeric"
                                })}
                            </strong>
                        </div>

                        <button
                            className="refresh-btn"
                            onClick={loadAll}
                            disabled={loading}
                        >
                            ↻ <span>Refresh</span>
                        </button>

                       <button
    className="secondary-btn"
    onClick={logout}
>
    Logout
</button>
                    </div>
                </header>

                <section className="content-area">
                    {(message || error) && (
                        <div className={
                            error
                                ? "alert error-alert"
                                : "alert success-alert"
                        }>
                            <span>{error || message}</span>

                            <button
                                onClick={() => {
                                    setMessage("");
                                    setError("");
                                }}
                            >
                                ×
                            </button>
                        </div>
                    )}

                    {loading && (
                        <div className="loading-bar">
                            <span></span>
                        </div>
                    )}

                    {renderPage()}
                </section>

                <footer className="main-footer">
                    <span>© {new Date().getFullYear()} Profit Guard</span>
                    <span>Business Management Dashboard</span>
                </footer>
            </main>
        </div>
    );
}

export default App;
