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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class DescribeCWPMachineVersionStatisticsResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>基础版主机数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BasicVersionNum")]
        public ulong? BasicVersionNum{ get; set; }

        /// <summary>
        /// <p>专业版主机数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProVersionNum")]
        public ulong? ProVersionNum{ get; set; }

        /// <summary>
        /// <p>旗舰版主机数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlagshipNum")]
        public ulong? FlagshipNum{ get; set; }

        /// <summary>
        /// <p>普惠版主机数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GeneralNum")]
        public ulong? GeneralNum{ get; set; }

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
            this.SetParamSimple(map, prefix + "BasicVersionNum", this.BasicVersionNum);
            this.SetParamSimple(map, prefix + "ProVersionNum", this.ProVersionNum);
            this.SetParamSimple(map, prefix + "FlagshipNum", this.FlagshipNum);
            this.SetParamSimple(map, prefix + "GeneralNum", this.GeneralNum);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

