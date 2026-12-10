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

namespace TencentCloud.Ocr.V20181119.Models
{
    using System.Collections.Generic;

    public class VerifyBizLicenseEnterprise4Request : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>统一社会信用代码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreditCode")]
        public string CreditCode{ get; set; }

        /// <summary>
        /// <p>企业名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EntName")]
        public string EntName{ get; set; }

        /// <summary>
        /// <p>法人代表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LrName")]
        public string LrName{ get; set; }

        /// <summary>
        /// <p>注册登记证件号码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdNum")]
        public string IdNum{ get; set; }

        /// <summary>
        /// <p>请求体被加密后的密文（Base64 编码）。支持将 CreditCode、EntName、LrName、IdNum 中任意一个、多个或全部字段组成 JSON 后整包加密。启用加密时，本参数与 Encryption 均必填；已加密字段在外层传 &quot;&quot;，其余字段在外层传明文。不加密时无需传入。 示例值：/9j/cpA8uWgtLjDSY.....HmPx1Lt1A==</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncryptedBody")]
        public string EncryptedBody{ get; set; }

        /// <summary>
        /// <p>敏感数据加密信息，具体结构见左侧链接。对四要素中任意一个、多个或全部字段进行加密时，本参数与 EncryptedBody 均必填；不加密时无需传入。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Encryption")]
        public Encryption Encryption{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CreditCode", this.CreditCode);
            this.SetParamSimple(map, prefix + "EntName", this.EntName);
            this.SetParamSimple(map, prefix + "LrName", this.LrName);
            this.SetParamSimple(map, prefix + "IdNum", this.IdNum);
            this.SetParamSimple(map, prefix + "EncryptedBody", this.EncryptedBody);
            this.SetParamObj(map, prefix + "Encryption.", this.Encryption);
        }
    }
}

