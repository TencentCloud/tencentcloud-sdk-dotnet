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

    public class OperateChannelTemplateResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>第三方应用平台的应用ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public string AppId{ get; set; }

        /// <summary>
        /// <p>合同模板ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateId")]
        public string TemplateId{ get; set; }

        /// <summary>
        /// <p>描述模板可见性更改的结果。</p><ul><li>all-success: 全部成功</li><li>part-success: 部分成功,失败的会在FailMessageList中展示</li><li>fail:全部失败, 失败的会在FailMessageList中展示</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperateResult")]
        public string OperateResult{ get; set; }

        /// <summary>
        /// <p>模板可见范围:<br><strong>all</strong>: 所有本第三方应用合作企业可见<br><strong>part</strong>: 指定的本第三方应用合作企业</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthTag")]
        public string AuthTag{ get; set; }

        /// <summary>
        /// <p>第三方平台子客企业标识列表，仅在select 模式下返回</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyOrganizationOpenIds")]
        public string[] ProxyOrganizationOpenIds{ get; set; }

        /// <summary>
        /// <p>操作失败信息数组</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailMessageList")]
        public AuthFailMessage[] FailMessageList{ get; set; }

        /// <summary>
        /// <p>授权的平台子企业数量，OperateType 为select 时返回。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Total")]
        public long? Total{ get; set; }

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
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "TemplateId", this.TemplateId);
            this.SetParamSimple(map, prefix + "OperateResult", this.OperateResult);
            this.SetParamSimple(map, prefix + "AuthTag", this.AuthTag);
            this.SetParamArraySimple(map, prefix + "ProxyOrganizationOpenIds.", this.ProxyOrganizationOpenIds);
            this.SetParamArrayObj(map, prefix + "FailMessageList.", this.FailMessageList);
            this.SetParamSimple(map, prefix + "Total", this.Total);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

