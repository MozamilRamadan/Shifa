// ignore: unused_import
import 'package:intl/intl.dart' as intl;

import 'app_localizations.dart';

// ignore_for_file: type=lint

/// The translations for English (`en`).
class AppLocalizationsEn extends AppLocalizations {
  AppLocalizationsEn([String locale = 'en']) : super(locale);

  @override
  String get appTitle => 'Shifa';

  @override
  String get welcome => 'Welcome';

  @override
  String get login => 'Login';

  @override
  String get language => 'Language';

  @override
  String get english => 'English';

  @override
  String get arabic => 'Arabic';

  @override
  String get selectLanguage => 'Select language';

  @override
  String get permissions => 'Permissions';

  @override
  String get requestPermission => 'Request Access';

  @override
  String get permissionStatus => 'Permission Status';

  @override
  String get pending => 'Pending';

  @override
  String get approved => 'Approved';

  @override
  String get revoked => 'Revoked';

  @override
  String get noPermissions => 'No permission requests found';

  @override
  String get retry => 'Retry';

  @override
  String get failedToLoadPermissions => 'Failed to load permissions';

  @override
  String get permissionRequests => 'Permission Requests';

  @override
  String get rejected => 'Rejected';

  @override
  String get doctorId => 'Doctor ID';

  @override
  String get createdAt => 'Requested At';

  @override
  String get expiresAt => 'Expires At';
}
