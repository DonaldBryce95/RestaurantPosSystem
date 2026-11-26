import { Navigate, Outlet } from "react-router-dom"
import { getRoles, isLoggedIn } from "../utils/auth"


type ProtectedRouteProps = {
  allowedRoles?: string[]
}

function getHomePage(roles: string[]): string {
  if (roles.includes("Admin")) return "/admin-dashboard"
  if (roles.includes("Waiter")) return "/floor-plan"
  if (roles.includes("Chef")) return "/kitchen"
  if (roles.includes("Bartender")) return "/bar"

  return "/"
}

function ProtectedRoute({ allowedRoles }: ProtectedRouteProps) {
  if (!isLoggedIn()) {
    return <Navigate to="/" replace />
  }

  const roles = getRoles()

  if (allowedRoles && !allowedRoles.some(role => roles.includes(role))) {
    return <Navigate to={getHomePage(roles)} replace />
  }
  
  return <Outlet />
}

export default ProtectedRoute