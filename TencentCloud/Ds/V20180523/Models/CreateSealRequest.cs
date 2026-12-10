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

namespace TencentCloud.Ds.V20180523.Models
{
    using System.Collections.Generic;

    public class CreateSealRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 模块名SealMng
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Module")]
        public string Module{ get; set; }

        /// <summary>
        /// 操作名CreateSeal
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operation")]
        public string Operation{ get; set; }

        /// <summary>
        /// 帐号ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountResId")]
        public string AccountResId{ get; set; }

        /// <summary>
        /// 签章链接，图片必须为png格式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImgUrl")]
        public string ImgUrl{ get; set; }

        /// <summary>
        /// 图片数据，base64编码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImgData")]
        public string ImgData{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Module", this.Module);
            this.SetParamSimple(map, prefix + "Operation", this.Operation);
            this.SetParamSimple(map, prefix + "AccountResId", this.AccountResId);
            this.SetParamSimple(map, prefix + "ImgUrl", this.ImgUrl);
            this.SetParamSimple(map, prefix + "ImgData", this.ImgData);
        }
    }
}

