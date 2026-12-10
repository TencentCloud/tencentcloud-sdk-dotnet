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

namespace TencentCloud.Dbbrain.V20210527.Models
{
    using System.Collections.Generic;

    public class DescribeTableSpaceDataRefreshTasksV2Request : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>服务产品类型，mysql, cynosdb, dcdb, mariadb, postgres, mongodb, tdstore, sqlserver</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Product")]
        public string Product{ get; set; }

        /// <summary>
        /// <p>集群 ID（dcdb 产品场景使用，与 InstanceId 二选一）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// <p>实例 ID，可选；为空时按用户维度查询。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>AsyncRequestIds（字段详细说明待补充）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AsyncRequestIds")]
        public long?[] AsyncRequestIds{ get; set; }

        /// <summary>
        /// <p>TaskStatuses（字段详细说明待补充）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskStatuses")]
        public string[] TaskStatuses{ get; set; }

        /// <summary>
        /// <p>任务创建时间起始（含），格式 yyyy-MM-dd HH:mm:ss。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>任务创建时间结束（含），格式 yyyy-MM-dd HH:mm:ss。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>默认 CreateTime。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderBy")]
        public string OrderBy{ get; set; }

        /// <summary>
        /// <p>默认 DESC。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderDirection")]
        public string OrderDirection{ get; set; }

        /// <summary>
        /// <p>查询开始位置（偏移量），默认 0。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// <p>列表查询数量，默认 10。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Product", this.Product);
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamArraySimple(map, prefix + "AsyncRequestIds.", this.AsyncRequestIds);
            this.SetParamArraySimple(map, prefix + "TaskStatuses.", this.TaskStatuses);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "OrderBy", this.OrderBy);
            this.SetParamSimple(map, prefix + "OrderDirection", this.OrderDirection);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
        }
    }
}

