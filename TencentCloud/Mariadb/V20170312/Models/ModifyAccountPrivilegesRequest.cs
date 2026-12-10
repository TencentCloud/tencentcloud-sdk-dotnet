/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Mariadb.V20170312.Models
{
    using System.Collections.Generic;

    public class ModifyAccountPrivilegesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实例 ID，格式如：tdsql-c1nl9rpv，与云数据库控制台页面中显示的实例 ID 相同。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 数据库的账号，包括用户名和域名。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Accounts")]
        public Account[] Accounts{ get; set; }

        /// <summary>
        /// 全局权限。其中，GlobalPrivileges 中权限的可选值为："SELECT","INSERT","UPDATE","DELETE","CREATE", "PROCESS", "DROP","REFERENCES","INDEX","ALTER","SHOW DATABASES","CREATE TEMPORARY TABLES","LOCK TABLES","EXECUTE","CREATE VIEW","SHOW VIEW","CREATE ROUTINE","ALTER ROUTINE","EVENT","TRIGGER"。
        /// 注意，不传该参数表示保留现有权限，如需清除，该字段传空数组。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GlobalPrivileges")]
        public string[] GlobalPrivileges{ get; set; }

        /// <summary>
        /// 数据库的权限。Privileges 权限的可选值为："SELECT","INSERT","UPDATE","DELETE","CREATE", "DROP","REFERENCES","INDEX","ALTER","CREATE TEMPORARY TABLES","LOCK TABLES","EXECUTE","CREATE VIEW","SHOW VIEW","CREATE ROUTINE","ALTER ROUTINE","EVENT","TRIGGER"。
        /// 注意，不传该参数表示保留现有权限，如需清除，请在复杂类型Privileges字段传空数组。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatabasePrivileges")]
        public DatabasePrivilege[] DatabasePrivileges{ get; set; }

        /// <summary>
        /// 数据库中表的权限。Privileges 权限的可选值为："SELECT","INSERT","UPDATE","DELETE","CREATE", "DROP","REFERENCES","INDEX","ALTER","CREATE VIEW","SHOW VIEW", "TRIGGER"。
        /// 注意，不传该参数表示保留现有权限，如需清除，请在复杂类型Privileges字段传空数组。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TablePrivileges")]
        public TablePrivilege[] TablePrivileges{ get; set; }

        /// <summary>
        /// 数据库表中列的权限。Privileges 权限的可选值为："SELECT","INSERT","UPDATE","REFERENCES"。
        /// 注意，不传该参数表示保留现有权限，如需清除，请在复杂类型Privileges字段传空数组。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColumnPrivileges")]
        public ColumnPrivilege[] ColumnPrivileges{ get; set; }

        /// <summary>
        /// 数据库视图的权限。Privileges 权限的可选值为："SELECT","INSERT","UPDATE","DELETE","CREATE", "DROP","REFERENCES","INDEX","ALTER","CREATE VIEW","SHOW VIEW", "TRIGGER"。
        /// 注意，不传该参数表示保留现有权限，如需清除，请在复杂类型Privileges字段传空数组。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ViewPrivileges")]
        public ViewPrivileges[] ViewPrivileges{ get; set; }

        /// <summary>
        /// 数据库函数的权限。Privileges 权限的可选值为："ALTER ROUTINE"，"EXECUTE"。
        /// 注意，不传该参数表示保留现有权限，如需清除，请在复杂类型Privileges字段传空数组。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FunctionPrivileges")]
        public FunctionPrivilege[] FunctionPrivileges{ get; set; }

        /// <summary>
        /// 数据库存储过程的权限。Privileges 权限的可选值为："ALTER ROUTINE"，"EXECUTE"。
        /// 注意，不传该参数表示保留现有权限，如需清除，请在复杂类型Privileges字段传空数组。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcedurePrivileges")]
        public ProcedurePrivilege[] ProcedurePrivileges{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamArrayObj(map, prefix + "Accounts.", this.Accounts);
            this.SetParamArraySimple(map, prefix + "GlobalPrivileges.", this.GlobalPrivileges);
            this.SetParamArrayObj(map, prefix + "DatabasePrivileges.", this.DatabasePrivileges);
            this.SetParamArrayObj(map, prefix + "TablePrivileges.", this.TablePrivileges);
            this.SetParamArrayObj(map, prefix + "ColumnPrivileges.", this.ColumnPrivileges);
            this.SetParamArrayObj(map, prefix + "ViewPrivileges.", this.ViewPrivileges);
            this.SetParamArrayObj(map, prefix + "FunctionPrivileges.", this.FunctionPrivileges);
            this.SetParamArrayObj(map, prefix + "ProcedurePrivileges.", this.ProcedurePrivileges);
        }
    }
}

