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

namespace TencentCloud.Oceanus.V20190422.Models
{
    using System.Collections.Generic;

    public class DescribeJobRuntimeInfoRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>作业ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobId")]
        public string JobId{ get; set; }

        /// <summary>
        /// <p>工作空间ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkSpaceId")]
        public string WorkSpaceId{ get; set; }

        /// <summary>
        /// <p>作业运行信息 key</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IncludeInfo")]
        public string[] IncludeInfo{ get; set; }

        /// <summary>
        /// <p>实例id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobInstanceSerialId")]
        public string JobInstanceSerialId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "JobId", this.JobId);
            this.SetParamSimple(map, prefix + "WorkSpaceId", this.WorkSpaceId);
            this.SetParamArraySimple(map, prefix + "IncludeInfo.", this.IncludeInfo);
            this.SetParamSimple(map, prefix + "JobInstanceSerialId", this.JobInstanceSerialId);
        }
    }
}

