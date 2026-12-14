import { useState } from "react";

type Props = {
  content: string;
};

const Info = (props: Props) => {
  console.log("render Info");
  const [text, setText] = useState("początkowa");
  return (
    <div>
      <label htmlFor="input">{props.content}</label>
      <input
        type="text"
        onChange={(e) => {
          setText(e.target.value);
        }}
        value={text}
      />
      <span>{text}</span>
      <button
        onClick={() => {
          setText("");
        }}
      >
        Kliknij mnie
      </button>
    </div>
  );
};

export default Info;
