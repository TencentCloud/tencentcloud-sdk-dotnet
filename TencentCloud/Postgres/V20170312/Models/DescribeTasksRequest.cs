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

namespace TencentCloud.Postgres.V20170312.Models
{
    using System.Collections.Generic;

    public class DescribeTasksRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>按照任务ID进行查询。其余云API中返回的FlowId和TaskId等价。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public ulong? TaskId{ get; set; }

        /// <summary>
        /// <p>按照数据库实例ID进行查询。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DBInstanceId")]
        public string DBInstanceId{ get; set; }

        /// <summary>
        /// <p>任务的最早开始时间，形如2024-08-23 00:00:00,默认只展示180天内的数据。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinStartTime")]
        public string MinStartTime{ get; set; }

        /// <summary>
        /// <p>任务的最晚开始时间，形如2024-08-23 00:00:00，默认为当前时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxStartTime")]
        public string MaxStartTime{ get; set; }

        /// <summary>
        /// <p>每页显示数量，取值范围为1-100，默认为返回20条。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// <p>数据偏移量，从0开始。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// <p>排序字段，支持StartTime,EndTime，默认为StartTime。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderBy")]
        public string OrderBy{ get; set; }

        /// <summary>
        /// <p>排序方式，包括升序：asc，降序：desc，默认为desc。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderByType")]
        public string OrderByType{ get; set; }

        /// <summary>
        /// <p>按任务类型过滤</p><p>取值参考：<a href="https://cloud.tencent.com/document/api/409/116177">DescribeTasks</a> 返回值 <code>TaskSet</code></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskType")]
        public string[] TaskType{ get; set; }

        /// <summary>
        /// <p>按任务状态过滤</p><p>取值参考：Initial-初始状态<br>Running-运行中<br>Success-成功<br>WaitSwitch-等待切换<br>Fail-失败</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string[] Status{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "DBInstanceId", this.DBInstanceId);
            this.SetParamSimple(map, prefix + "MinStartTime", this.MinStartTime);
            this.SetParamSimple(map, prefix + "MaxStartTime", this.MaxStartTime);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "OrderBy", this.OrderBy);
            this.SetParamSimple(map, prefix + "OrderByType", this.OrderByType);
            this.SetParamArraySimple(map, prefix + "TaskType.", this.TaskType);
            this.SetParamArraySimple(map, prefix + "Status.", this.Status);
        }
    }
}

