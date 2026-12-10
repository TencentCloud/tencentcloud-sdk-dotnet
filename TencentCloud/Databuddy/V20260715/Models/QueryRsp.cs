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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class QueryRsp : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>应用ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public string AppId{ get; set; }

        /// <summary>
        /// <p>创建时间戳(毫秒)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>SQL脚本创建人UIN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateUserUin")]
        public string CreateUserUin{ get; set; }

        /// <summary>
        /// <p>SQL脚本负责人UIN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InchargeUserUin")]
        public string InchargeUserUin{ get; set; }

        /// <summary>
        /// <p>父文件夹ID，根目录为空</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParentFolderId")]
        public string ParentFolderId{ get; set; }

        /// <summary>
        /// <p>节点全路径，由各节点名称组成，如 /aaa/bbb/ccc.sql</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Path")]
        public string Path{ get; set; }

        /// <summary>
        /// <p>权限信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Permissions")]
        public string Permissions{ get; set; }

        /// <summary>
        /// <p>SQL脚本配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryConfig")]
        public QueryConfig QueryConfig{ get; set; }

        /// <summary>
        /// <p>SQL脚本ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryId")]
        public string QueryId{ get; set; }

        /// <summary>
        /// <p>SQL脚本名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryName")]
        public string QueryName{ get; set; }

        /// <summary>
        /// <p>是否已发布</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReleaseStatus")]
        public bool? ReleaseStatus{ get; set; }

        /// <summary>
        /// <p>状态：active(活跃) 或 deleted(已删除)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>SQL脚本存储信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Storage")]
        public QueryStorage Storage{ get; set; }

        /// <summary>
        /// <p>更新时间戳(毫秒)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>SQL脚本最近一次操作人UIN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateUserUin")]
        public string UpdateUserUin{ get; set; }

        /// <summary>
        /// <p>工作空间ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "CreateUserUin", this.CreateUserUin);
            this.SetParamSimple(map, prefix + "InchargeUserUin", this.InchargeUserUin);
            this.SetParamSimple(map, prefix + "ParentFolderId", this.ParentFolderId);
            this.SetParamSimple(map, prefix + "Path", this.Path);
            this.SetParamSimple(map, prefix + "Permissions", this.Permissions);
            this.SetParamObj(map, prefix + "QueryConfig.", this.QueryConfig);
            this.SetParamSimple(map, prefix + "QueryId", this.QueryId);
            this.SetParamSimple(map, prefix + "QueryName", this.QueryName);
            this.SetParamSimple(map, prefix + "ReleaseStatus", this.ReleaseStatus);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamObj(map, prefix + "Storage.", this.Storage);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "UpdateUserUin", this.UpdateUserUin);
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
        }
    }
}

