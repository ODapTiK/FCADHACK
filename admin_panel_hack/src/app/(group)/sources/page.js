import styles from "./page.module.css";
import Sources from "@/components/sources/Sources";

export default function Config() {
    return (
        <main className={styles.main}>
          <h1 style={{marginLeft: "40px"}}>Источники данных</h1>
          <Sources/>
        </main>
    );
}