import { useState } from "react";
import image from ".././assets/obraz.jpg";
import "./Mobile.css";

const Mobile = () => {
  const [likes, setLikes] = useState(0);

  function handleClickLikes(): void {
    setLikes((prev) => prev + 1);
  }
  function handleClickDisLikes(): void {
    setLikes((prev) => {
      return prev - 1 > 0 ? prev - 1 : 0;
    });
  }

  return (
    <section
      style={{
        border: "solid 1px grey",
        width: "400px",
      }}
    >
      <h1
        style={{
          marginTop: "20px",
        }}
      >
        Domek w górach
      </h1>
      <img src={image} alt="" />
      <section
        style={{
          backgroundColor: "#008080",
          width: "400px",
          textAlign: "center",
        }}
      >
        <button onClick={() => handleClickLikes()}>POLUB</button>
        <button onClick={() => handleClickDisLikes()}>USUŃ</button>
        <button onClick={() => console.log("Brak serwisu zapisu!!")}>
          ZAPISZ
        </button>
      </section>
      <section
        style={{
          textAlign: "end",
          fontSize: "22px",
        }}
      >
        {likes} polubień
      </section>
      <hr style={{ height: "2px", border: 0, backgroundColor: "gray" }} />
      <section
        style={{
          minHeight: "200px",
          padding: "10px",
        }}
      >
        <p
          style={{
            fontSize: "22px",
          }}
        >
          Opis
        </p>
        <p>
          Odwiedź komfortowy domek w Sudetach, blisko do szlaków turystycznych
        </p>
      </section>
    </section>
  );
};

export default Mobile;
