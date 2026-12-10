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

namespace TencentCloud.Cwp.V20180228.Models
{
    using System.Collections.Generic;

    public class DescribeLicenseWhiteConfigResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>旗舰版 配置信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlagShip")]
        public VersionWhiteConfig FlagShip{ get; set; }

        /// <summary>
        /// <p>专业版 配置信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Professional")]
        public VersionWhiteConfig Professional{ get; set; }

        /// <summary>
        /// <p>轻量版 配置信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrattWhitney")]
        public VersionWhiteConfig PrattWhitney{ get; set; }

        /// <summary>
        /// <p>重保授权包 配置信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RASP")]
        public VersionWhiteConfig RASP{ get; set; }

        /// <summary>
        /// <p>日志分析配置信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LOG")]
        public VersionWhiteConfig LOG{ get; set; }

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
            this.SetParamObj(map, prefix + "FlagShip.", this.FlagShip);
            this.SetParamObj(map, prefix + "Professional.", this.Professional);
            this.SetParamObj(map, prefix + "PrattWhitney.", this.PrattWhitney);
            this.SetParamObj(map, prefix + "RASP.", this.RASP);
            this.SetParamObj(map, prefix + "LOG.", this.LOG);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

