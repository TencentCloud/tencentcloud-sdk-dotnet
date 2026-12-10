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

    public class DescribeAIAnalysisRobotInfoResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>机器人配置url</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("URL")]
        public string URL{ get; set; }

        /// <summary>
        /// <p>访问token</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessToken")]
        public string AccessToken{ get; set; }

        /// <summary>
        /// <p>aes key</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AesKey")]
        public string AesKey{ get; set; }

        /// <summary>
        /// <p>机器人ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BotID")]
        public string BotID{ get; set; }

        /// <summary>
        /// <p>二维码图片获取地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QrcodeImageContext")]
        public string QrcodeImageContext{ get; set; }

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
            this.SetParamSimple(map, prefix + "URL", this.URL);
            this.SetParamSimple(map, prefix + "AccessToken", this.AccessToken);
            this.SetParamSimple(map, prefix + "AesKey", this.AesKey);
            this.SetParamSimple(map, prefix + "BotID", this.BotID);
            this.SetParamSimple(map, prefix + "QrcodeImageContext", this.QrcodeImageContext);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

