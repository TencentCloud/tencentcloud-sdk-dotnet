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

namespace TencentCloud.Trocket.V20230308.Models
{
    using System.Collections.Generic;

    public class CreateRoleRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 腾讯云 RocketMQ 实例 ID，从 [DescribeFusionInstanceList](https://cloud.tencent.com/document/api/1493/106745) 接口或控制台获得。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 角色名称，不能为空，只支持数字 大小写字母 分隔符("_","-")，不能超过 32 个字符
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Role")]
        public string Role{ get; set; }

        /// <summary>
        /// 是否开启生产权限
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PermWrite")]
        public bool? PermWrite{ get; set; }

        /// <summary>
        /// 是否开启消费权限
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PermRead")]
        public bool? PermRead{ get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// 权限类型，默认按集群授权（Cluster：集群级别；TopicAndGroup：主题&消费组级别）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PermType")]
        public string PermType{ get; set; }

        /// <summary>
        /// Topic&Group维度权限配置，权限类型为 TopicAndGroup 时必填
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DetailedPerms")]
        public DetailedRolePerm[] DetailedPerms{ get; set; }

        /// <summary>
        /// AK、SK的生成方式，AUTO：后端自动生成，MANUAL：用户手动输入
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoleGenerateMode")]
        public string RoleGenerateMode{ get; set; }

        /// <summary>
        /// 选择MANUAL模式下，需要手动输入AK值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessKey")]
        public string AccessKey{ get; set; }

        /// <summary>
        /// 选择MANUAL模式下，需要手动输入SK值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretKey")]
        public string SecretKey{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Role", this.Role);
            this.SetParamSimple(map, prefix + "PermWrite", this.PermWrite);
            this.SetParamSimple(map, prefix + "PermRead", this.PermRead);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "PermType", this.PermType);
            this.SetParamArrayObj(map, prefix + "DetailedPerms.", this.DetailedPerms);
            this.SetParamSimple(map, prefix + "RoleGenerateMode", this.RoleGenerateMode);
            this.SetParamSimple(map, prefix + "AccessKey", this.AccessKey);
            this.SetParamSimple(map, prefix + "SecretKey", this.SecretKey);
        }
    }
}

