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

namespace TencentCloud.Essbasic.V20210526.Models
{
    using System.Collections.Generic;

    public class CreateBatchSignPinsUrlResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>链接到期时间，在此时间前该设置密码链接都有效。</p><p>单位：秒级时间戳。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public long? ExpireTime{ get; set; }

        /// <summary>
        /// <p>跳转至腾讯电子签小程序批量设置pin码的<strong>长链接</strong>地址，格式类似于https://res.ess.tencent.cn/xxx。<br>打开此链接将会展示H5中间页面，随后唤起腾讯电子签小程序以进行批量设置pin码。</p><p>注意：</p><ol><li>该链接不支持小程序嵌入，仅支持<strong>移动端浏览器</strong>打开。</li><li><font color="red">生成的链路后面不能再增加参数</font>（会出现覆盖链接中已有参数导致错误）。</li></ol><p>链接默认有效时长为7天。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperateLongUrl")]
        public string OperateLongUrl{ get; set; }

        /// <summary>
        /// <p>跳转至腾讯电子签小程序批量设置pin码的<strong>短链接</strong>地址，格式类似于 https://essurl.cn/xxx  打开此链接将会展示H5中间页面，随后唤起腾讯电子签小程序以进行批量设置pin码。<br>注意：</p><ol><li>该链接不支持小程序嵌入，仅支持<strong>移动端浏览器</strong>打开。</li><li><font color="red">生成的链路后面不能再增加参数</font>（会出现覆盖链接中已有参数导致错误）。</li></ol><p>链接默认有效时长为7天。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperateShortUrl")]
        public string OperateShortUrl{ get; set; }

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
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamSimple(map, prefix + "OperateLongUrl", this.OperateLongUrl);
            this.SetParamSimple(map, prefix + "OperateShortUrl", this.OperateShortUrl);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

