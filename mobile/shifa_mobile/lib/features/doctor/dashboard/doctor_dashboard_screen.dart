import 'package:flutter/material.dart';

class DoctorDashboardScreen extends StatelessWidget {
  const DoctorDashboardScreen({super.key});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Shifa - Doctor'),
      ),
      body: const Center(
        child: Text(
          'Doctor Dashboard',
          style: TextStyle(fontSize: 24),
        ),
      ),
    );
  }
}