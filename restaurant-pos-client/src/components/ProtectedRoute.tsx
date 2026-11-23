import { Navigate, Outlet } from "react-router-dom"
import { getRoles, isLoggedIn } from "../utils/Auth"


type ProtectedRouteProps = {
  allowedRoles?: string[]
}

function ProtectedRoute({ allowedRoles }: ProtectedRouteProps) {
  if (!isLoggedIn()) {
    return <Navigate to="/" replace />
  }

  const roles = getRoles()

  if (allowedRoles && !allowedRoles.some(role => roles.includes(role))) {
    return <Navigate to="/floor-plan" replace />
  }

  return <Outlet />
}

export default ProtectedRoute