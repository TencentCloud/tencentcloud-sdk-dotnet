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

namespace TencentCloud.Ccc.V20200210.Models
{
    using System.Collections.Generic;

    public class CreateOwnNumberApplyRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 应用 ID（必填），可以查看 https://console.cloud.tencent.com/ccc
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SdkAppId")]
        public ulong? SdkAppId{ get; set; }

        /// <summary>
        /// SIP通道ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SipTrunkId")]
        public long? SipTrunkId{ get; set; }

        /// <summary>
        /// 线路相关参数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DetailList")]
        public OwnNumberApplyDetailItem[] DetailList{ get; set; }

        /// <summary>
        /// 送号前缀
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Prefix")]
        public string Prefix{ get; set; }

        /// <summary>
        /// 国内长途手机前缀码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MobileNddPrefix")]
        public string MobileNddPrefix{ get; set; }

        /// <summary>
        /// 同市固话去掉区号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocalNumberTrimAC")]
        public bool? LocalNumberTrimAC{ get; set; }

        /// <summary>
        /// 被叫格式透传 （完成透传用户输入，不做处理）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CalleeFormatPassthrough")]
        public bool? CalleeFormatPassthrough{ get; set; }

        /// <summary>
        /// 主叫格式透传 （完成透传用户输入，不做处理）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CallerFormatPassthrough")]
        public bool? CallerFormatPassthrough{ get; set; }

        /// <summary>
        /// 国际长途前缀码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InternationalNumberPrefix")]
        public string InternationalNumberPrefix{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SdkAppId", this.SdkAppId);
            this.SetParamSimple(map, prefix + "SipTrunkId", this.SipTrunkId);
            this.SetParamArrayObj(map, prefix + "DetailList.", this.DetailList);
            this.SetParamSimple(map, prefix + "Prefix", this.Prefix);
            this.SetParamSimple(map, prefix + "MobileNddPrefix", this.MobileNddPrefix);
            this.SetParamSimple(map, prefix + "LocalNumberTrimAC", this.LocalNumberTrimAC);
            this.SetParamSimple(map, prefix + "CalleeFormatPassthrough", this.CalleeFormatPassthrough);
            this.SetParamSimple(map, prefix + "CallerFormatPassthrough", this.CallerFormatPassthrough);
            this.SetParamSimple(map, prefix + "InternationalNumberPrefix", this.InternationalNumberPrefix);
        }
    }
}

