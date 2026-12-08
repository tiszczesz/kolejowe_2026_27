import './App.css'
import ServerComp from './components/ServerComp'
import { servers, type Server } from './models/server'

function App() {
  

  return (
    <>
     <h1>Lista serwerów: <i>ilość: {servers.length}</i></h1>
     <ServerComp server={servers[0]} />
     <ServerComp server={servers[1]} />
     <ServerComp server={servers[2]} />
     <ServerComp server={servers[3]} />
     <ServerComp server={servers[4]} />
    </>
  )
}

export default App
