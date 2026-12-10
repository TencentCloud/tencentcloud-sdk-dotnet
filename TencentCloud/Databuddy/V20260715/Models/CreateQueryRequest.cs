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

    public class CreateQueryRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>SQL脚本名称，必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryName")]
        public string QueryName{ get; set; }

        /// <summary>
        /// <p>工作空间ID，必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>父文件夹ID，根目录为空字符串。来源：ListFiles 接口返回的 FileId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParentFolderId")]
        public string ParentFolderId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "QueryName", this.QueryName);
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "ParentFolderId", this.ParentFolderId);
        }
    }
}

