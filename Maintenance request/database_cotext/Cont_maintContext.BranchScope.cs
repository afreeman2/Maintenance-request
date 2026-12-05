using Microsoft.EntityFrameworkCore;
using Maintenance_request.data;

namespace Maintenance_request.database_cotext;

public partial class Cont_maintContext
{
    #region نطاق الفرع الحالي لاستعلامات بيانات الصيانة

    // يقرأ الفرع والموقع من جلسة الدخول عند تنفيذ الاستعلام.
    private short CurrentBranchScopeId => App.Branch_ID;
    private short CurrentLocationScopeId => App.Location_ID;
    private string CurrentLocationScopeName => App.Location;

    // يقيد بيانات الصيانة بالمفتاح المركب للفرع والموقع؛ Branch_ID في سجل الإشعار يظل رمز مرحلة.
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<T_Location>().HasQueryFilter(row => CurrentBranchScopeId > 0
            && row.Branch_ID == CurrentBranchScopeId);
        modelBuilder.Entity<T_Build>().HasQueryFilter(row => CurrentBranchScopeId > 0
            && CurrentLocationScopeId > 0 && row.Branch_ID == CurrentBranchScopeId
            && row.Location_ID == CurrentLocationScopeId && row.Location == CurrentLocationScopeName);
        modelBuilder.Entity<T_Mangment_Request>().HasQueryFilter(row => CurrentBranchScopeId > 0
            && CurrentLocationScopeId > 0 && row.Branch_ID == CurrentBranchScopeId
            && row.Location_ID == CurrentLocationScopeId && row.Location == CurrentLocationScopeName);
        modelBuilder.Entity<T_Service>().HasQueryFilter(row => CurrentBranchScopeId > 0
            && CurrentLocationScopeId > 0 && row.Branch_ID == CurrentBranchScopeId
            && row.Location_ID == CurrentLocationScopeId && row.Location == CurrentLocationScopeName);
        modelBuilder.Entity<T_Emergency_MaintenanceCost>().HasQueryFilter(row => CurrentBranchScopeId > 0
            && CurrentLocationScopeId > 0 && row.Branch_ID == CurrentBranchScopeId
            && row.Location_ID == CurrentLocationScopeId && row.Location == CurrentLocationScopeName);
        modelBuilder.Entity<T_Maintenance_Request>().HasQueryFilter(row => CurrentBranchScopeId > 0
            && CurrentLocationScopeId > 0 && row.Branch_ID == CurrentBranchScopeId
            && row.Location_ID == CurrentLocationScopeId && row.Location == CurrentLocationScopeName);
    }

    #endregion
}
