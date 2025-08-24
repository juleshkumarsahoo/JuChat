
import { useEffect, useState } from 'react';
import './App.css'
import Typography from '@mui/material/Typography';
import List from '@mui/icons-material/List';
import ListItemText from '@mui/material/ListItemText';
import ListItem from '@mui/material/ListItem';
import axios from 'axios';

function App() {
  const title = "JuChat";
  const [Activities, setActivities] = useState<Activity[]>([]);

  useEffect(() => {
    axios.get<Activity[]>('https://localhost:7064/api/activities')
      .then(response => setActivities(response.data))

      return () => {}
  }, []);

  return (
    <>
      <Typography variant="h3">{title}</Typography>
      <List>
        {Activities.map((Act) =>
        (
          <ListItem key={Act.id}>
            <ListItemText>{Act.title}</ListItemText>
          </ListItem>
        )
        )}
      </List>
    </>
  )
}

export default App
