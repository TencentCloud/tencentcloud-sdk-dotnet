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

namespace TencentCloud.Captcha.V20190722.Models
{
    using System.Collections.Generic;

    public class DescribeCaptchaMiniDataSumResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 请求总量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GetSum")]
        public long? GetSum{ get; set; }

        /// <summary>
        /// 请求验证成功量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VfySuccSum")]
        public long? VfySuccSum{ get; set; }

        /// <summary>
        /// 请求验证量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VfySum")]
        public long? VfySum{ get; set; }

        /// <summary>
        /// 拦截攻击量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttackSum")]
        public long? AttackSum{ get; set; }

        /// <summary>
        /// 返回信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CaptchaMsg")]
        public string CaptchaMsg{ get; set; }

        /// <summary>
        /// 成功返回0  其它失败
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CaptchaCode")]
        public long? CaptchaCode{ get; set; }

        /// <summary>
        /// 票据校验总量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckTicketSum")]
        public long? CheckTicketSum{ get; set; }

        /// <summary>
        /// 票据验证通过量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TicketThroughputSum")]
        public long? TicketThroughputSum{ get; set; }

        /// <summary>
        /// 票据验证拦截量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TicketInterceptSum")]
        public long? TicketInterceptSum{ get; set; }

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
            this.SetParamSimple(map, prefix + "GetSum", this.GetSum);
            this.SetParamSimple(map, prefix + "VfySuccSum", this.VfySuccSum);
            this.SetParamSimple(map, prefix + "VfySum", this.VfySum);
            this.SetParamSimple(map, prefix + "AttackSum", this.AttackSum);
            this.SetParamSimple(map, prefix + "CaptchaMsg", this.CaptchaMsg);
            this.SetParamSimple(map, prefix + "CaptchaCode", this.CaptchaCode);
            this.SetParamSimple(map, prefix + "CheckTicketSum", this.CheckTicketSum);
            this.SetParamSimple(map, prefix + "TicketThroughputSum", this.TicketThroughputSum);
            this.SetParamSimple(map, prefix + "TicketInterceptSum", this.TicketInterceptSum);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

