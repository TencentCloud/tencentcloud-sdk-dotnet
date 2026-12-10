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

namespace TencentCloud.Organization.V20210331.Models
{
    using System.Collections.Generic;

    public class CreateOrganizationMemberRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>成员名称。最大长度为25个字符，支持英文字母、数字、汉字、符号+@、&amp;._[]-:,</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>关系策略。取值：Financial</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyType")]
        public string PolicyType{ get; set; }

        /// <summary>
        /// <p>成员财务权限ID列表。取值：1-查看账单、2-查看余额、3-资金划拨（若需要开启资金划拨权限，请联系您的商务经理内部开通。）、4-合并出账、5-开票、6-优惠继承、7-代付费、8-成本分析、9-预算管理、10-信用额度设置（若需要开启信用额度设置权限，请联系您的商务经理内部开通。），1、2 默认必须</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PermissionIds")]
        public ulong?[] PermissionIds{ get; set; }

        /// <summary>
        /// <p>成员所属部门的节点ID。可以通过<a href="https://cloud.tencent.com/document/product/850/82926">DescribeOrganizationNodes</a>获取</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeId")]
        public long? NodeId{ get; set; }

        /// <summary>
        /// <p>账号名称。最大长度为25个字符，支持英文字母、数字、汉字、符号+@、&amp;._[]-:,</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountName")]
        public string AccountName{ get; set; }

        /// <summary>
        /// <p>备注。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// <p>成员创建记录ID。创建异常重试时需要</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordId")]
        public long? RecordId{ get; set; }

        /// <summary>
        /// <p>代付者Uin。成员代付费时需要</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayUin")]
        public string PayUin{ get; set; }

        /// <summary>
        /// <p>成员访问身份ID列表。可以调用ListOrganizationIdentity获取，1默认支持</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdentityRoleID")]
        public ulong?[] IdentityRoleID{ get; set; }

        /// <summary>
        /// <p>认证主体关系ID。给不同主体创建成员时需要，可以调用DescribeOrganizationAuthNode获取</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthRelationId")]
        public long? AuthRelationId{ get; set; }

        /// <summary>
        /// <p>成员标签列表。最大10个</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "PolicyType", this.PolicyType);
            this.SetParamArraySimple(map, prefix + "PermissionIds.", this.PermissionIds);
            this.SetParamSimple(map, prefix + "NodeId", this.NodeId);
            this.SetParamSimple(map, prefix + "AccountName", this.AccountName);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "RecordId", this.RecordId);
            this.SetParamSimple(map, prefix + "PayUin", this.PayUin);
            this.SetParamArraySimple(map, prefix + "IdentityRoleID.", this.IdentityRoleID);
            this.SetParamSimple(map, prefix + "AuthRelationId", this.AuthRelationId);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
        }
    }
}

