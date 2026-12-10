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

    public class SignUrlInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 签署链接，过期时间为90天
        /// 
        /// 注：<font color="red">生成的链路后面不能再增加参数</font>（会出现覆盖链接中已有参数导致错误）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SignUrl")]
        public string SignUrl{ get; set; }

        /// <summary>
        /// 合同过期时间戳，单位秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Deadline")]
        public long? Deadline{ get; set; }

        /// <summary>
        /// 当流程为顺序签署此参数有效时，数字越小优先级越高，暂不支持并行签署 可选
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SignOrder")]
        public long? SignOrder{ get; set; }

        /// <summary>
        /// 签署人编号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SignId")]
        public string SignId{ get; set; }

        /// <summary>
        /// 自定义用户编号
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomUserId")]
        [System.Obsolete]
        public string CustomUserId{ get; set; }

        /// <summary>
        /// 用户姓名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 用户手机号码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mobile")]
        public string Mobile{ get; set; }

        /// <summary>
        /// 签署参与者机构名字
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrganizationName")]
        public string OrganizationName{ get; set; }

        /// <summary>
        /// 参与者类型, 类型如下:
        /// **ORGANIZATION**:企业经办人
        /// **PERSON**: 自然人
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproverType")]
        public string ApproverType{ get; set; }

        /// <summary>
        /// 经办人身份证号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdCardNumber")]
        public string IdCardNumber{ get; set; }

        /// <summary>
        /// 签署链接对应流程Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowId")]
        public string FlowId{ get; set; }

        /// <summary>
        /// 企业经办人 用户在渠道的编号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenId")]
        public string OpenId{ get; set; }

        /// <summary>
        /// 合同组签署链接对应的合同组id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowGroupId")]
        public string FlowGroupId{ get; set; }

        /// <summary>
        /// 二维码，在生成动态签署人跳转封面页链接时返回
        /// 
        /// 注：`此二维码下载链接有效期为5分钟，可下载二维码后本地保存，二维码有效期为90天。`
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SignQrcodeUrl")]
        public string SignQrcodeUrl{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SignUrl", this.SignUrl);
            this.SetParamSimple(map, prefix + "Deadline", this.Deadline);
            this.SetParamSimple(map, prefix + "SignOrder", this.SignOrder);
            this.SetParamSimple(map, prefix + "SignId", this.SignId);
            this.SetParamSimple(map, prefix + "CustomUserId", this.CustomUserId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Mobile", this.Mobile);
            this.SetParamSimple(map, prefix + "OrganizationName", this.OrganizationName);
            this.SetParamSimple(map, prefix + "ApproverType", this.ApproverType);
            this.SetParamSimple(map, prefix + "IdCardNumber", this.IdCardNumber);
            this.SetParamSimple(map, prefix + "FlowId", this.FlowId);
            this.SetParamSimple(map, prefix + "OpenId", this.OpenId);
            this.SetParamSimple(map, prefix + "FlowGroupId", this.FlowGroupId);
            this.SetParamSimple(map, prefix + "SignQrcodeUrl", this.SignQrcodeUrl);
        }
    }
}

