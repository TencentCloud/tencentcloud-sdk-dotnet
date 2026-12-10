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

namespace TencentCloud.Tsf.V20180326.Models
{
    using System.Collections.Generic;

    public class ApiGroupInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Api Group Id
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public string GroupId{ get; set; }

        /// <summary>
        /// Api Group 名称
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupName")]
        public string GroupName{ get; set; }

        /// <summary>
        /// 分组上下文
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupContext")]
        public string GroupContext{ get; set; }

        /// <summary>
        /// 鉴权类型。 secret： 密钥鉴权； none:无鉴权
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthType")]
        public string AuthType{ get; set; }

        /// <summary>
        /// 发布状态, drafted: 未发布。 released: 发布
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 分组创建时间 如:2019-06-20 15:51:28
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// 分组更新时间 如:2019-06-20 15:51:28
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdatedTime")]
        public string UpdatedTime{ get; set; }

        /// <summary>
        /// api分组已绑定的网关部署组
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BindedGatewayDeployGroups")]
        public GatewayDeployGroup[] BindedGatewayDeployGroups{ get; set; }

        /// <summary>
        /// api 个数
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiCount")]
        public long? ApiCount{ get; set; }

        /// <summary>
        /// 访问group的ACL类型
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AclMode")]
        public string AclMode{ get; set; }

        /// <summary>
        /// 描述
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 分组类型。 ms： 微服务分组； external:外部Api分组
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupType")]
        public string GroupType{ get; set; }

        /// <summary>
        /// 网关实例的类型
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayInstanceType")]
        public string GatewayInstanceType{ get; set; }

        /// <summary>
        /// 网关实例ID
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayInstanceId")]
        public string GatewayInstanceId{ get; set; }

        /// <summary>
        /// 命名空间参数key值
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NamespaceNameKey")]
        public string NamespaceNameKey{ get; set; }

        /// <summary>
        /// 微服务名参数key值
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceNameKey")]
        public string ServiceNameKey{ get; set; }

        /// <summary>
        /// 命名空间参数位置，path，header或query，默认是path
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NamespaceNameKeyPosition")]
        public string NamespaceNameKeyPosition{ get; set; }

        /// <summary>
        /// 微服务名参数位置，path，header或query，默认是path
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceNameKeyPosition")]
        public string ServiceNameKeyPosition{ get; set; }

        /// <summary>
        /// 网关实例ID列表
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayInstanceIdList")]
        public string[] GatewayInstanceIdList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamSimple(map, prefix + "GroupName", this.GroupName);
            this.SetParamSimple(map, prefix + "GroupContext", this.GroupContext);
            this.SetParamSimple(map, prefix + "AuthType", this.AuthType);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "UpdatedTime", this.UpdatedTime);
            this.SetParamArrayObj(map, prefix + "BindedGatewayDeployGroups.", this.BindedGatewayDeployGroups);
            this.SetParamSimple(map, prefix + "ApiCount", this.ApiCount);
            this.SetParamSimple(map, prefix + "AclMode", this.AclMode);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "GroupType", this.GroupType);
            this.SetParamSimple(map, prefix + "GatewayInstanceType", this.GatewayInstanceType);
            this.SetParamSimple(map, prefix + "GatewayInstanceId", this.GatewayInstanceId);
            this.SetParamSimple(map, prefix + "NamespaceNameKey", this.NamespaceNameKey);
            this.SetParamSimple(map, prefix + "ServiceNameKey", this.ServiceNameKey);
            this.SetParamSimple(map, prefix + "NamespaceNameKeyPosition", this.NamespaceNameKeyPosition);
            this.SetParamSimple(map, prefix + "ServiceNameKeyPosition", this.ServiceNameKeyPosition);
            this.SetParamArraySimple(map, prefix + "GatewayInstanceIdList.", this.GatewayInstanceIdList);
        }
    }
}

