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

    public class ListQueryRunsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>SQL脚本ID，必填。来源：CreateQuery / ListQueries 接口返回的 QueryId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryId")]
        public string QueryId{ get; set; }

        /// <summary>
        /// <p>工作空间ID，必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>结束时间戳(毫秒)，可选</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public long? EndTime{ get; set; }

        /// <summary>
        /// <p>请求的数据页数，默认值为1，取值大于等于1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNumber")]
        public long? PageNumber{ get; set; }

        /// <summary>
        /// <p>每页显示的数据条数，默认值为10，最小值为10，最大值为200</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }

        /// <summary>
        /// <p>运行记录ID列表，可选（不传返回全部）来源：ListQueryRuns 接口返回的 RunId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunIds")]
        public string[] RunIds{ get; set; }

        /// <summary>
        /// <p>起始时间戳(毫秒)，可选，默认查询近30天</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public long? StartTime{ get; set; }

        /// <summary>
        /// <p>SQL脚本版本ID，获取指定版本下的运行记录，可选。来源：ListCodeFileVersions 接口返回的 VersionId。不传则读取最新版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VersionId")]
        public string VersionId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "QueryId", this.QueryId);
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "PageNumber", this.PageNumber);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamArraySimple(map, prefix + "RunIds.", this.RunIds);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "VersionId", this.VersionId);
        }
    }
}

