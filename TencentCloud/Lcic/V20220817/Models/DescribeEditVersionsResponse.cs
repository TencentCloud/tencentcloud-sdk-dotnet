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

namespace TencentCloud.Lcic.V20220817.Models
{
    using System.Collections.Generic;

    public class DescribeEditVersionsResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>课堂ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClassId")]
        public ulong? ClassId{ get; set; }

        /// <summary>
        /// <p>当前课堂最新的版本号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatestVersionNo")]
        public ulong? LatestVersionNo{ get; set; }

        /// <summary>
        /// <p>当前课堂设置的主版本号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MainVersion")]
        public ulong? MainVersion{ get; set; }

        /// <summary>
        /// <p>当前课堂所有版本信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Versions")]
        public EditVersions[] Versions{ get; set; }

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
            this.SetParamSimple(map, prefix + "ClassId", this.ClassId);
            this.SetParamSimple(map, prefix + "LatestVersionNo", this.LatestVersionNo);
            this.SetParamSimple(map, prefix + "MainVersion", this.MainVersion);
            this.SetParamArrayObj(map, prefix + "Versions.", this.Versions);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

