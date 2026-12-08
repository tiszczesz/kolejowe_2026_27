import "./App.css";
import PersonInfo from "./components/PersonInfo";
import { type Person, persons } from "./Models/Person";
function App() {
  return (
    <>
      <PersonInfo person={persons[0]} />
      <PersonInfo person={persons[1]} />
      <PersonInfo person={persons[2]} />
      <PersonInfo person={persons[3]} />
      <PersonInfo person={persons[4]} />
    </>
  );
}

export default App;
