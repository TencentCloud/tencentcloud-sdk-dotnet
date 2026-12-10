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

namespace TencentCloud.Live.V20180801.Models
{
    using System.Collections.Generic;

    public class DescribePullTransformPushInfoResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 时长统计数据列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataInfoList")]
        public TaskDurationInfo[] DataInfoList{ get; set; }

        /// <summary>
        /// 拉流转推得总时长
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalDuration")]
        public ulong? TotalDuration{ get; set; }

        /// <summary>
        /// 拉流转推得总时长（秒）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalDurationSecond")]
        public ulong? TotalDurationSecond{ get; set; }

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
            this.SetParamArrayObj(map, prefix + "DataInfoList.", this.DataInfoList);
            this.SetParamSimple(map, prefix + "TotalDuration", this.TotalDuration);
            this.SetParamSimple(map, prefix + "TotalDurationSecond", this.TotalDurationSecond);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

