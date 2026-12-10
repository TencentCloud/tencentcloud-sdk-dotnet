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

    public class GetQueryRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>工作空间ID，必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>是否返回SQL脚本内容，true：返回，false：不返回，默认false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IncludeContent")]
        public bool? IncludeContent{ get; set; }

        /// <summary>
        /// <p>SQL脚本ID，与QueryPath二选一。来源CreateQuery / ListQueryRuns 接口返回的 QueryId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryId")]
        public string QueryId{ get; set; }

        /// <summary>
        /// <p>SQL脚本路径，与QueryId入参二选一</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryPath")]
        public string QueryPath{ get; set; }

        /// <summary>
        /// <p>版本id（不带就读当前版本）来源：ListCodeFileVersions 接口返回的 VersionId。不传则读取最新版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VersionId")]
        public string VersionId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "IncludeContent", this.IncludeContent);
            this.SetParamSimple(map, prefix + "QueryId", this.QueryId);
            this.SetParamSimple(map, prefix + "QueryPath", this.QueryPath);
            this.SetParamSimple(map, prefix + "VersionId", this.VersionId);
        }
    }
}

