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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class ReleaseSummary : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>创建时间 (Unix时间戳,秒级)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>发布描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>发布ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReleaseId")]
        public string ReleaseId{ get; set; }

        /// <summary>
        /// <p>发布状态。枚举值: 1:待发布, 2:发布中, 3:发布成功, 4:发布失败, 5:审核中, 6:审核成功, 7:审核失败, 8:发布成功回调处理中, 9:发布暂停, 10:申诉审核中, 11:申诉审核通过, 12:申诉审核不通过</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// <p>状态描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusDescription")]
        public string StatusDescription{ get; set; }

        /// <summary>
        /// <p>应用分享访问控制</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppShareAccessControl")]
        public AppShareAccessControl AppShareAccessControl{ get; set; }

        /// <summary>
        /// <p>发布渠道ID列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelIdList")]
        public string[] ChannelIdList{ get; set; }

        /// <summary>
        /// <p>企业共享配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CorpShareConfig")]
        public CorpShareConfig CorpShareConfig{ get; set; }

        /// <summary>
        /// <p>portal配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PortalShareConfig")]
        public PortalShareConfig PortalShareConfig{ get; set; }

        /// <summary>
        /// <p>A2A配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("A2AConfig")]
        public A2AConfig A2AConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "ReleaseId", this.ReleaseId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "StatusDescription", this.StatusDescription);
            this.SetParamObj(map, prefix + "AppShareAccessControl.", this.AppShareAccessControl);
            this.SetParamArraySimple(map, prefix + "ChannelIdList.", this.ChannelIdList);
            this.SetParamObj(map, prefix + "CorpShareConfig.", this.CorpShareConfig);
            this.SetParamObj(map, prefix + "PortalShareConfig.", this.PortalShareConfig);
            this.SetParamObj(map, prefix + "A2AConfig.", this.A2AConfig);
        }
    }
}

