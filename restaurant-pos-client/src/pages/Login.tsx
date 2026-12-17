import React, { useState } from "react"
import { useNavigate } from "react-router-dom"
import { getRoles } from "../utils/auth"
import './Login.css'

function Login() {
  const [email, setEmail] = useState("")
  const [emailError, setEmailError] = useState("")
  const [password, setPassword] = useState("")
  const [passwordError, setPasswordError] = useState("")
  const [error, setError] = useState("")

  const navigate = useNavigate()

  const handleLogin = async (event: React.SubmitEvent) => {
    event.preventDefault()

    setError("")
    setEmailError("")
    setPasswordError("")

    if(!email.trim())
    {
      setEmailError("Please enter your email")
      return
    }

    if(!password)
    {
      setPasswordError("Please enter your password")
      return
    }
    try
    {
      const response = await fetch(`/api/auth/login`, {
        method: "POST",
        headers: {
          "Content-Type": "application/json"
        },
        body: JSON.stringify({
          email: email.trim(),
          password
        })
      })

      if(!response.ok)
      {
        setError("Invalid email or password.")
        return
      }

      const token: string = await response.text()

      localStorage.setItem("token", token)

      const roles = getRoles()

      if (roles.includes("Admin")) {
        navigate("/admin-dashboard")
      } else if (roles.includes("Waiter")) {
        navigate("/floor-plan")
      } else if (roles.includes("Chef")) {
        navigate("/kitchen")
      } else if (roles.includes("Bartender")) {
        navigate("/bar")
      } else {
        navigate("/")
      }
    }
    catch(error)
    {
      console.error("Actual error:", error)
      setError("Unable to connect to server.")
    }   
  }
  return (
    <main className="login-page">
      <div className="login-card">
        <h1>Login</h1>
          {error && (
            <p className="validation-error">
              {error}
            </p>
          )}

        <form className="login-form" onSubmit={handleLogin}>
        <div className="form-group">
          {emailError && (
          <p className="validation-error">{emailError}</p>
          )}
          <label htmlFor="email">Email</label>
          <input
          id="email"
          type="email"
          value={email}
          onChange={event => {
            setEmail(event.target.value)
            setEmailError("")
            setError("")
          }}
          />
        </div>

        <div className="form-group">
          {passwordError && (
          <p className="validation-error">{passwordError}</p>
          )}
          <label htmlFor="password">Password</label>
          <input
          id="password"
          type="password"
          value={password}
          onChange={event => {
            setPassword(event.target.value)
            setPasswordError("")
            setError("")
          }}
          />
        </div>

        <button className="login-button" type="submit">
          Login
        </button>
      </form>
      </div>
    </main>
  )
}

export default Login