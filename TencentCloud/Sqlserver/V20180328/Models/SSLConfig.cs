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

namespace TencentCloud.Sqlserver.V20180328.Models
{
    using System.Collections.Generic;

    public class SSLConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>SSL加密状态，<br>enable-已开启<br>disable-未开启<br>enable_doing-开启中<br>disable_doing-关闭中<br>renew_doing-更新中<br>wait_doing-等待维护时间内执行</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Encryption")]
        public string Encryption{ get; set; }

        /// <summary>
        /// <p>SSL证书有效期，时间格式 YYYY-MM-DD HH:MM:SS</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SSLValidityPeriod")]
        public string SSLValidityPeriod{ get; set; }

        /// <summary>
        /// <p>SSL证书有效性，0-无效，1-有效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SSLValidity")]
        public ulong? SSLValidity{ get; set; }

        /// <summary>
        /// <p>是否是KMS的CMK证书</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsKMS")]
        public long? IsKMS{ get; set; }

        /// <summary>
        /// <p>KMS中购买的用户主密钥ID（CMK）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CMKId")]
        public string CMKId{ get; set; }

        /// <summary>
        /// <p>CMK所属的地域，不同地域的CMK数据不互通</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CMKRegion")]
        public string CMKRegion{ get; set; }

        /// <summary>
        /// <p>SSL证书来源（云端/自定义）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertificateSource")]
        public string CertificateSource{ get; set; }

        /// <summary>
        /// <p>自定义SSL证书ID</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertificateName")]
        public string CertificateName{ get; set; }

        /// <summary>
        /// <p>自定义SSL证书中携带的SAN信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubjectAltName")]
        public string[] SubjectAltName{ get; set; }

        /// <summary>
        /// <p>自定义SSL证书生效日期</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertBeginTime")]
        public string CertBeginTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Encryption", this.Encryption);
            this.SetParamSimple(map, prefix + "SSLValidityPeriod", this.SSLValidityPeriod);
            this.SetParamSimple(map, prefix + "SSLValidity", this.SSLValidity);
            this.SetParamSimple(map, prefix + "IsKMS", this.IsKMS);
            this.SetParamSimple(map, prefix + "CMKId", this.CMKId);
            this.SetParamSimple(map, prefix + "CMKRegion", this.CMKRegion);
            this.SetParamSimple(map, prefix + "CertificateSource", this.CertificateSource);
            this.SetParamSimple(map, prefix + "CertificateName", this.CertificateName);
            this.SetParamArraySimple(map, prefix + "SubjectAltName.", this.SubjectAltName);
            this.SetParamSimple(map, prefix + "CertBeginTime", this.CertBeginTime);
        }
    }
}

