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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class DescribeEmrApplicationStaticsResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 作业统计信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Statics")]
        public ApplicationStatics[] Statics{ get; set; }

        /// <summary>
        /// 总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCount")]
        public long? TotalCount{ get; set; }

        /// <summary>
        /// 可选择的队列名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Queues")]
        public string[] Queues{ get; set; }

        /// <summary>
        /// 可选择的用户名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Users")]
        public string[] Users{ get; set; }

        /// <summary>
        /// 可选择的作业类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationTypes")]
        public string[] ApplicationTypes{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Statics.", this.Statics);
            this.SetParamSimple(map, prefix + "TotalCount", this.TotalCount);
            this.SetParamArraySimple(map, prefix + "Queues.", this.Queues);
            this.SetParamArraySimple(map, prefix + "Users.", this.Users);
            this.SetParamArraySimple(map, prefix + "ApplicationTypes.", this.ApplicationTypes);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

