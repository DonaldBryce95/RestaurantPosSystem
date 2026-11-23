import { Link, useLocation, useNavigate } from 'react-router-dom'
import { getRoles, logout } from '../utils/Auth'
import './NavBar.css'

function NavBar() {
  const location = useLocation()

  const navigate = useNavigate()

  const roles = getRoles()

  if (location.pathname === "/") {
    return null
  }

  function handleLogout() {
    logout()
    navigate("/", { replace: true })
  }
  return (
    <nav>
      {roles.includes("Admin") && (
        <Link to="/admin-dashboard">Admin Dashboard</Link>
      )}
      {(roles.includes("Admin") || roles.includes("Chef")) && (
        <Link to="/kitchen">Kitchen</Link>
      )}
      {(roles.includes("Admin") || roles.includes("Bartender")) && (
        <Link to="/bar">Bar</Link>
      )}
      {(roles.includes("Admin") || roles.includes("Waiter")) && (
        <Link to="/floor-plan">Floor Plan</Link>
      )}
      <button
      className='navbar-logout'
        onClick={handleLogout}>
          Logout
      </button>
    </nav>
  )
}

export default NavBar