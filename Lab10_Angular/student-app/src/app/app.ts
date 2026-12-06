
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  students: string[] = ['Asha', 'Ravi', 'Meena'];
  newStudent: string = '';

  // Add a new student
  addStudent() {
    const name = this.newStudent.trim();

    if (name !== '') {
      this.students.push(name);
      this.newStudent = '';
    }
  }

  // Delete a student using their position in the array
  deleteStudent(index: number) {
    this.students.splice(index, 1);
  }
}
