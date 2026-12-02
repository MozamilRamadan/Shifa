import 'package:flutter/material.dart';

class DoctorPermissionsScreen extends StatelessWidget {
  const DoctorPermissionsScreen({super.key});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('My Patients')),
      body: const Center(child: Text('My Patients')),
    );
  }
}
