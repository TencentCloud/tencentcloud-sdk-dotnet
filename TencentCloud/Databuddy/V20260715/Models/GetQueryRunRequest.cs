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

    public class GetQueryRunRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>子查询执行ID（对应底层 JobExecutionId），必填。来源：ListQueryRuns 接口返回的 ExecutionId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecutionId")]
        public string ExecutionId{ get; set; }

        /// <summary>
        /// <p>运行记录ID（对应底层 JobId），必填。来源：ListQueryRuns 接口返回的 RunId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunId")]
        public string RunId{ get; set; }

        /// <summary>
        /// <p>工作空间ID，必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ExecutionId", this.ExecutionId);
            this.SetParamSimple(map, prefix + "RunId", this.RunId);
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
        }
    }
}

