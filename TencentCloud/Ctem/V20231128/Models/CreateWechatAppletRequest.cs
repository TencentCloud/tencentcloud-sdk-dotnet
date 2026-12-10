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

namespace TencentCloud.Ctem.V20231128.Models
{
    using System.Collections.Generic;

    public class CreateWechatAppletRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 企业Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomerId")]
        public long? CustomerId{ get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 图片地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Logo")]
        public string Logo{ get; set; }

        /// <summary>
        /// 账号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountId")]
        public string AccountId{ get; set; }

        /// <summary>
        /// 二维码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QrCode")]
        public string QrCode{ get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 子公司
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnterpriseUid")]
        public string EnterpriseUid{ get; set; }

        /// <summary>
        /// 账号Appid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountAppid")]
        public string AccountAppid{ get; set; }

        /// <summary>
        /// 认证主体
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordSubject")]
        public string RecordSubject{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CustomerId", this.CustomerId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Logo", this.Logo);
            this.SetParamSimple(map, prefix + "AccountId", this.AccountId);
            this.SetParamSimple(map, prefix + "QrCode", this.QrCode);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "EnterpriseUid", this.EnterpriseUid);
            this.SetParamSimple(map, prefix + "AccountAppid", this.AccountAppid);
            this.SetParamSimple(map, prefix + "RecordSubject", this.RecordSubject);
        }
    }
}

