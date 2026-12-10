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

namespace TencentCloud.Ess.V20201111.Models
{
    using System.Collections.Generic;

    public class ContractReviewWebUrlOption : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>禁用暂存。 默认 false，设置为 true 会隐藏界面上的临时保存按钮</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisableTemporaryStore")]
        public bool? DisableTemporaryStore{ get; set; }

        /// <summary>
        /// <p>禁用导出。默认 false，设置为 true 会隐藏界面上的导出按钮</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisableExport")]
        public bool? DisableExport{ get; set; }

        /// <summary>
        /// <p>禁用重新审查。默认 false，设置为 true 会隐藏界面上的重新审查按钮</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisableReviewAgain")]
        public bool? DisableReviewAgain{ get; set; }

        /// <summary>
        /// <p>禁用二维码分享。默认 false，设置为 true 会隐藏界面上的分享二维码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisableWxQrcode")]
        public bool? DisableWxQrcode{ get; set; }

        /// <summary>
        /// <p>禁用忽略风险。默认false，设置为true，会根据用户合同审查忽略风险权限点决定是否禁用忽略选项。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisableIgnoreRisk")]
        public bool? DisableIgnoreRisk{ get; set; }

        /// <summary>
        /// <p>关闭原文修改。默认false，设置为true，根据用户合同审查修订操作权限点决定能否修改、一键修订原文。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisableRevisedRisk")]
        public bool? DisableRevisedRisk{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DisableTemporaryStore", this.DisableTemporaryStore);
            this.SetParamSimple(map, prefix + "DisableExport", this.DisableExport);
            this.SetParamSimple(map, prefix + "DisableReviewAgain", this.DisableReviewAgain);
            this.SetParamSimple(map, prefix + "DisableWxQrcode", this.DisableWxQrcode);
            this.SetParamSimple(map, prefix + "DisableIgnoreRisk", this.DisableIgnoreRisk);
            this.SetParamSimple(map, prefix + "DisableRevisedRisk", this.DisableRevisedRisk);
        }
    }
}

