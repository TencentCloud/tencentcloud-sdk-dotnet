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

    public class Recipient : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>合同参与方的角色ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecipientId")]
        public string RecipientId{ get; set; }

        /// <summary>
        /// <p>参与者类型, 可以选择的类型如下:</p><ul><li> **ENTERPRISE** :此角色为企业参与方</li><li> **INDIVIDUAL** :此角色为个人参与方</li><li> **PROMOTER** :此角色是发起方</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecipientType")]
        public string RecipientType{ get; set; }

        /// <summary>
        /// <p>合同参与方的角色描述，长度不能超过100，只能由中文、字母、数字和下划线组成。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>合同参与方的角色名字，长度不能超过20，只能由中文、字母、数字和下划线组成。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoleName")]
        public string RoleName{ get; set; }

        /// <summary>
        /// <p>是否需要校验，<br>true-是，<br>false-否</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequireValidation")]
        public bool? RequireValidation{ get; set; }

        /// <summary>
        /// <p>是否必须填写，<br>true-是，<br>false-否</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequireSign")]
        public bool? RequireSign{ get; set; }

        /// <summary>
        /// <p>内部字段，签署类型</p><p>枚举值：</p><ul><li>0： 人脸</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SignType")]
        public long? SignType{ get; set; }

        /// <summary>
        /// <p>签署顺序：数字越小优先级越高</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoutingOrder")]
        public long? RoutingOrder{ get; set; }

        /// <summary>
        /// <p>是否是发起方，<br>true-是<br>false-否</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsPromoter")]
        public bool? IsPromoter{ get; set; }

        /// <summary>
        /// <p>签署人查看合同校验方式, 支持的类型如下:</p><ul><li> 1 :实名认证查看</li><li> 2 :手机号校验查看</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproverVerifyTypes")]
        public long?[] ApproverVerifyTypes{ get; set; }

        /// <summary>
        /// <p>签署人进行合同签署时的认证方式，支持的类型如下:</p><ul><li> 1 :人脸认证</li><li> 2 :签署密码</li><li> 3 :运营商三要素认证</li><li> 4 :UKey认证</li><li> 5 :设备指纹识别</li><li> 6 :设备面容识别</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproverSignTypes")]
        public long?[] ApproverSignTypes{ get; set; }

        /// <summary>
        /// <p>签署方是否可以转他人处理</p><ul><li> **false** : ( 默认)可以转他人处理</li><li> **true** :不可以转他人处理</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NoTransfer")]
        public bool? NoTransfer{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RecipientId", this.RecipientId);
            this.SetParamSimple(map, prefix + "RecipientType", this.RecipientType);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "RoleName", this.RoleName);
            this.SetParamSimple(map, prefix + "RequireValidation", this.RequireValidation);
            this.SetParamSimple(map, prefix + "RequireSign", this.RequireSign);
            this.SetParamSimple(map, prefix + "SignType", this.SignType);
            this.SetParamSimple(map, prefix + "RoutingOrder", this.RoutingOrder);
            this.SetParamSimple(map, prefix + "IsPromoter", this.IsPromoter);
            this.SetParamArraySimple(map, prefix + "ApproverVerifyTypes.", this.ApproverVerifyTypes);
            this.SetParamArraySimple(map, prefix + "ApproverSignTypes.", this.ApproverSignTypes);
            this.SetParamSimple(map, prefix + "NoTransfer", this.NoTransfer);
        }
    }
}

