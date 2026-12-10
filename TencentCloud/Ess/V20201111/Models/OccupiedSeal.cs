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

    public class OccupiedSeal : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>电子印章编号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SealId")]
        public string SealId{ get; set; }

        /// <summary>
        /// <p>电子印章名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SealName")]
        public string SealName{ get; set; }

        /// <summary>
        /// <p>电子印章授权时间戳，单位秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateOn")]
        public long? CreateOn{ get; set; }

        /// <summary>
        /// <p>电子印章授权人的UserId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Creator")]
        public string Creator{ get; set; }

        /// <summary>
        /// <p>电子印章策略Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SealPolicyId")]
        public string SealPolicyId{ get; set; }

        /// <summary>
        /// <p>印章状态</p><p>枚举值：</p><ul><li>CHECKING： 待审核</li><li>SUCCESS： 启用状态</li><li>FAIL： 审核拒绝</li><li>DISABLE： 已停用</li><li>STOPPED： 已终止</li><li>VOID： 已作废</li><li>INVALID： 已失效</li><li>CHECKING-SADM： 待超管审核</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SealStatus")]
        public string SealStatus{ get; set; }

        /// <summary>
        /// <p>审核失败原因</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailReason")]
        public string FailReason{ get; set; }

        /// <summary>
        /// <p>印章图片url，5分钟内有效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// <p>印章类型,OFFICIAL-企业公章, CONTRACT-合同专用章,ORGANIZATIONSEAL-企业印章(本地上传印章类型),LEGAL_PERSON_SEAL-法人印章</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SealType")]
        public string SealType{ get; set; }

        /// <summary>
        /// <p>用印申请是否为永久授权，true-是，false-否</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAllTime")]
        public bool? IsAllTime{ get; set; }

        /// <summary>
        /// <p>授权人列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizedUsers")]
        public AuthorizedUser[] AuthorizedUsers{ get; set; }

        /// <summary>
        /// <p>印章扩展数据信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtendScene")]
        public ExtendScene ExtendScene{ get; set; }

        /// <summary>
        /// <p>印章的真实宽度，单位毫米</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealWidth")]
        public long? RealWidth{ get; set; }

        /// <summary>
        /// <p>印章的真实高度，单位毫米</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealHeight")]
        public long? RealHeight{ get; set; }

        /// <summary>
        /// <p>自定义子类型印章</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubSealType")]
        public string SubSealType{ get; set; }

        /// <summary>
        /// <p>自定义子类型印章名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubSealName")]
        public string SubSealName{ get; set; }

        /// <summary>
        /// <p>印章描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SealDescription")]
        public string SealDescription{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SealId", this.SealId);
            this.SetParamSimple(map, prefix + "SealName", this.SealName);
            this.SetParamSimple(map, prefix + "CreateOn", this.CreateOn);
            this.SetParamSimple(map, prefix + "Creator", this.Creator);
            this.SetParamSimple(map, prefix + "SealPolicyId", this.SealPolicyId);
            this.SetParamSimple(map, prefix + "SealStatus", this.SealStatus);
            this.SetParamSimple(map, prefix + "FailReason", this.FailReason);
            this.SetParamSimple(map, prefix + "Url", this.Url);
            this.SetParamSimple(map, prefix + "SealType", this.SealType);
            this.SetParamSimple(map, prefix + "IsAllTime", this.IsAllTime);
            this.SetParamArrayObj(map, prefix + "AuthorizedUsers.", this.AuthorizedUsers);
            this.SetParamObj(map, prefix + "ExtendScene.", this.ExtendScene);
            this.SetParamSimple(map, prefix + "RealWidth", this.RealWidth);
            this.SetParamSimple(map, prefix + "RealHeight", this.RealHeight);
            this.SetParamSimple(map, prefix + "SubSealType", this.SubSealType);
            this.SetParamSimple(map, prefix + "SubSealName", this.SubSealName);
            this.SetParamSimple(map, prefix + "SealDescription", this.SealDescription);
        }
    }
}

