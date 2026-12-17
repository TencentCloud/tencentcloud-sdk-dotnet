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

namespace TencentCloud.Trtc.V20190722.Models
{
    using System.Collections.Generic;

    public class McuPublishCdnParam : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>CDN转推URL，只支持RTMP链接。注：若更新转推时，URL有任何变化，都会断流重推。建议接入<a href="https://cloud.tencent.com/document/product/647/88552">推流回调</a>，及时感知推流状态。推流失败时，可以更换推流URL后重推。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublishCdnUrl")]
        public string PublishCdnUrl{ get; set; }

        /// <summary>
        /// <p>是否是腾讯云CDN，0为转推非腾讯云CDN，1为转推腾讯CDN，不携带该参数默认为1。注意：1，为避免误产生转推费用，该参数建议明确填写，转推非腾讯云CDN时会产生转推费用，详情参见接口文档说明；2，国内站默认只支持转推腾讯云CDN，如您有转推第三方CDN需求，请联系腾讯云技术支持。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsTencentCdn")]
        public ulong? IsTencentCdn{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PublishCdnUrl", this.PublishCdnUrl);
            this.SetParamSimple(map, prefix + "IsTencentCdn", this.IsTencentCdn);
        }
    }
}

