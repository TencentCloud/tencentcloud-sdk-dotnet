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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class GetComputeRsp : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 接入信息列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessInfos")]
        public ComputeAccessInfo[] AccessInfos{ get; set; }

        /// <summary>
        /// 基本信息
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BasicInfo")]
        public ComputeBasicInfo BasicInfo{ get; set; }

        /// <summary>
        /// 计费模式。枚举值：postpaid（按量计费）、prepaid（包年包月）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillType")]
        public string BillType{ get; set; }

        /// <summary>
        /// 资源能力列表：当前调用者对该计算资源拥有的操作能力，由平台 ACL 权限按最高档位收敛后返回。取值：read（查看资源）、read1（备用查看标识，历史兼容字段，始终与 read 成对返回、语义相同且无独立业务含义，调用方按 read 判断即可）、edit（编辑资源配置）、delete（删除资源）、manage（管理资源，含授权、变配与绑定）、run（启动资源）、stop（停止资源）、use（使用资源提交任务）。返回规则：MANAGE 档返回 read/read1/delete/edit/manage/run/stop/use 共 8 项；EDIT 档返回 read/read1/edit/run/stop/use；USE 档返回 read/read1/use；VIEW 档返回 read/read1；无查看权限时 GetCompute 直接返回权限错误，不返回空列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Capabilities")]
        public string[] Capabilities{ get; set; }

        /// <summary>
        /// 创建时间，Unix 时间戳（毫秒）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 创建者
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Creator")]
        public string Creator{ get; set; }

        /// <summary>
        /// 描述信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 引擎 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineId")]
        public string EngineId{ get; set; }

        /// <summary>
        /// 引擎地域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineRegion")]
        public string EngineRegion{ get; set; }

        /// <summary>
        /// 到期时间，Unix 时间戳（毫秒）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpirationTime")]
        public string ExpirationTime{ get; set; }

        /// <summary>
        /// 付费信息
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayInfo")]
        public PayInfoOpenAPI PayInfo{ get; set; }

        /// <summary>
        /// 资源配置信息
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceConfig")]
        public ComputeConfig ResourceConfig{ get; set; }

        /// <summary>
        /// 更新时间，Unix 时间戳（毫秒）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "AccessInfos.", this.AccessInfos);
            this.SetParamObj(map, prefix + "BasicInfo.", this.BasicInfo);
            this.SetParamSimple(map, prefix + "BillType", this.BillType);
            this.SetParamArraySimple(map, prefix + "Capabilities.", this.Capabilities);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "Creator", this.Creator);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "EngineId", this.EngineId);
            this.SetParamSimple(map, prefix + "EngineRegion", this.EngineRegion);
            this.SetParamSimple(map, prefix + "ExpirationTime", this.ExpirationTime);
            this.SetParamObj(map, prefix + "PayInfo.", this.PayInfo);
            this.SetParamObj(map, prefix + "ResourceConfig.", this.ResourceConfig);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
        }
    }
}

