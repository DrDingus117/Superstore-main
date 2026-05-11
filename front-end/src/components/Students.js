import { useEffect, useState } from "react";

export default function Students() {
    const [students, setStudents] = useState([]);

    useEffect(() => {
       fetch("http://localhost:5014/api/addresses")
            .then(res => res.json())
            .then(data => setStudents(data))
            .catch(err => console.log("API error:", err));
    }, []);

    return (
        <div>
            <h2>Students</h2>

            {students.length === 0 ? (
                <p>No data found or API not running</p>
            ) : (
                <ul>
                    {students.map(s => (
                        <li key={s.studentId}>
                            {s.firstName} {s.lastName}
                        </li>
                    ))}
                </ul>
            )}
        </div>
    );
}