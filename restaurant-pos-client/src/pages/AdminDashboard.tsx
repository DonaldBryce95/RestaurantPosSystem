import { useNavigate } from 'react-router-dom'
import './AdminDashboard.css'

function AdminDashboard() {

  const navigate = useNavigate()
  return (
    <div className="admin-dashboard-page">
      <h1>Admin Dashboard</h1>

      <div className="admin-dashboard-cards">
        <div 
        className="admin-card"
        onClick={() => navigate("/admin-menuitems")}>
          <h2>Menu Items</h2>
        </div>

        <div
        className="admin-card"
        onClick={() => navigate("/admin-categories")}>
          <h2>Categories</h2>
        </div>

        <div className="admin-card">
          <h2>Reports</h2>
        </div>

        <div className="admin-card">
          <h2>Employees</h2>
        </div>
      </div>
    </div>
  )
}

export default AdminDashboard