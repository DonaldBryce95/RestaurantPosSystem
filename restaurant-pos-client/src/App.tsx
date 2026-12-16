import { BrowserRouter, Routes, Route } from "react-router-dom"
import FloorPlan from "./pages/FloorPlan";
import NavBar from "./components/NavBar";
import Menu from "./pages/Menu";
import Kitchen from "./pages/Kitchen";
import Bar from "./pages/Bar";
import Login from "./pages/Login";
import ProtectedRoute from "./components/ProtectedRoute"
import AdminDashboard from "./pages/AdminDashboard";
import AdminMenuItems from "./pages/AdminMenuItems";
import EditInventoryItem from "./pages/EditInventoryItem";
import AddMenuItem from "./pages/AddMenuItem"
import AdminCategories from "./pages/AdminCategories";
import EditCategory from "./pages/EditCategory";
import AddCategory from "./pages/AddCategory";

function App() {
  return (
    <BrowserRouter>
    <NavBar />
    <Routes>
      <Route path="/" element={<Login />} />

      <Route element={<ProtectedRoute />}>
        <Route element={<ProtectedRoute allowedRoles={["Admin"]} />}>
          <Route path="/admin-dashboard" element={<AdminDashboard />} />
          <Route path="/admin-menuitems" element={<AdminMenuItems />} />
          <Route path="/admin-categories" element={<AdminCategories />} />
          <Route path="/admin-menuitems/edit/:inventoryItemId" element={<EditInventoryItem/>} />
          <Route path="/admin-categories/edit/:categoryId" element={<EditCategory/>} />
          <Route path="/admin-menuitems/add" element={<AddMenuItem />} />
          <Route path="/admin-categories/add" element={<AddCategory />} />
        </Route>

        <Route element={<ProtectedRoute allowedRoles={["Admin", "Waiter"]} />}>
          <Route path="/floor-plan" element={<FloorPlan />} />
          <Route path="/menu/:tableId" element={<Menu />} />
        </Route>

        <Route element={<ProtectedRoute allowedRoles={["Admin", "Chef"]} />}>
          <Route path="/kitchen" element={<Kitchen />} />
        </Route>

        <Route element={<ProtectedRoute allowedRoles={["Admin", "Bartender"]} />}>
          <Route path="/bar" element={<Bar />} />
        </Route>
      </Route>
    </Routes>
    </BrowserRouter>
  )
}

export default App