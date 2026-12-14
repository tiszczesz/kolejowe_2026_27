import type { Person } from "../Models/Person";
import "./PersonInfo.css";
import personPng from "../assets/person.png";

type Props = {
  person: Person;
};

const PersonInfo = (props: Props) => {
  return (
    <div
      className="person"
      style={{
        backgroundColor: props.person.age < 18 ? "lightblue" : "lightgray",
      }}
    >
      <h4
        style={{
          color: props.person.gender === "female" ? "red" : "green",
        }}
      >
        {props.person.firstname} {props.person.lastname}
      </h4>
      <div>
        <img src={personPng} alt="obrazek" />
      </div>
    </div>
  );
};

export default PersonInfo;
