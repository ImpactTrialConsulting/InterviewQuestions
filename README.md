# Question 5 - React Component
Please read and analyze the attached code.

Explain what it accomplishes.  If you notice anything that won't work as intended, please call it out.

```tsx
import { useState, useEffect } from "react";

interface CountdownTimerProps {
  startFrom: number;
}

export function CountdownTimer({ startFrom }: CountdownTimerProps) {
  const [count, setCount] = useState(startFrom);
  const [running, setRunning] = useState(false);

  useEffect(() => {
    if (!running) return;

    const interval = setInterval(() => {
      setCount(count - 1);

      if (count <= 1) {
        clearInterval(interval);
        setRunning(false);
      }
    }, 1000);

    return () => clearInterval(interval);
  }, [running]);

  return (
    <div>
      <p style={{ fontSize: "3rem" }}>{count}</p>
      <button onClick={() => { setCount(startFrom); setRunning(true); }}>
        Start
      </button>
      <button onClick={() => setRunning(false)}>Stop</button>
    </div>
  );
}

```