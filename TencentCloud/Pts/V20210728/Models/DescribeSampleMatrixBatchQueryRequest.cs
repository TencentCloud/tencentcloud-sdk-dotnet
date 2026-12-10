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

namespace TencentCloud.Pts.V20210728.Models
{
    using System.Collections.Generic;

    public class DescribeSampleMatrixBatchQueryRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 任务ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobId")]
        public string JobId{ get; set; }

        /// <summary>
        /// 项目ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// 场景ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScenarioId")]
        public string ScenarioId{ get; set; }

        /// <summary>
        /// 查询语句
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Queries")]
        public InternalMetricQuery[] Queries{ get; set; }

        /// <summary>
        /// 最多返回的数据点个数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxPoint")]
        public long? MaxPoint{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "JobId", this.JobId);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "ScenarioId", this.ScenarioId);
            this.SetParamArrayObj(map, prefix + "Queries.", this.Queries);
            this.SetParamSimple(map, prefix + "MaxPoint", this.MaxPoint);
        }
    }
}

