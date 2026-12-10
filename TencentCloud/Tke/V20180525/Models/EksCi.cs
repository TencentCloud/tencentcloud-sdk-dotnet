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

namespace TencentCloud.Tke.V20180525.Models
{
    using System.Collections.Generic;

    public class EksCi : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 自动为用户创建的EipId
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoCreatedEipId")]
        public string AutoCreatedEipId{ get; set; }

        /// <summary>
        /// 为容器实例关联 CAM 角色，value 填写 CAM 角色名称，容器实例可获取该 CAM 角色包含的权限策略，方便 容器实例 内的程序进行如购买资源、读写存储等云资源操作。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CamRoleName")]
        public string CamRoleName{ get; set; }

        /// <summary>
        /// 容器列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Containers")]
        public Container[] Containers{ get; set; }

        /// <summary>
        /// CPU大小
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cpu")]
        public float? Cpu{ get; set; }

        /// <summary>
        /// CPU类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CpuType")]
        public string CpuType{ get; set; }

        /// <summary>
        /// 接到请求后的系统创建时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreationTime")]
        public string CreationTime{ get; set; }

        /// <summary>
        /// 容器实例绑定的Eip地址，注意可能为空
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EipAddress")]
        public string EipAddress{ get; set; }

        /// <summary>
        /// EKS Container Instance Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EksCiId")]
        public string EksCiId{ get; set; }

        /// <summary>
        /// EKS Container Instance Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EksCiName")]
        public string EksCiName{ get; set; }

        /// <summary>
        /// 数据卷信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EksCiVolume")]
        public EksCiVolume EksCiVolume{ get; set; }

        /// <summary>
        /// GPU卡数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GpuCount")]
        public ulong? GpuCount{ get; set; }

        /// <summary>
        /// GPU类型。如无使用GPU则不返回
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GpuType")]
        public string GpuType{ get; set; }

        /// <summary>
        /// 初始化容器列表
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InitContainers")]
        public Container[] InitContainers{ get; set; }

        /// <summary>
        /// 内存大小
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Memory")]
        public float? Memory{ get; set; }

        /// <summary>
        /// 容器状态是否持久化
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PersistStatus")]
        public bool? PersistStatus{ get; set; }

        /// <summary>
        /// 内网ip地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateIp")]
        public string PrivateIp{ get; set; }

        /// <summary>
        /// 容器组的重启策略
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RestartPolicy")]
        public string RestartPolicy{ get; set; }

        /// <summary>
        /// 容器组运行的安全上下文
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityContext")]
        public SecurityContext SecurityContext{ get; set; }

        /// <summary>
        /// 安全组ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroupIds")]
        public string[] SecurityGroupIds{ get; set; }

        /// <summary>
        /// 返回容器组创建状态：Pending，Running，Succeeded，Failed。其中：
        /// Failed （运行失败）指的容器组退出，RestartPolilcy为Never， 有容器exitCode非0；
        /// Succeeded（运行成功）指的是容器组退出了，RestartPolicy为Never或onFailure，所有容器exitCode都为0；
        /// Failed和Succeeded这两种状态都会停止运行，停止计费。
        /// Pending是创建中，Running是 运行中。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 实例所属子网Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// 容器全部成功退出后的时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SucceededTime")]
        public string SucceededTime{ get; set; }

        /// <summary>
        /// 实例所属VPC的Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AutoCreatedEipId", this.AutoCreatedEipId);
            this.SetParamSimple(map, prefix + "CamRoleName", this.CamRoleName);
            this.SetParamArrayObj(map, prefix + "Containers.", this.Containers);
            this.SetParamSimple(map, prefix + "Cpu", this.Cpu);
            this.SetParamSimple(map, prefix + "CpuType", this.CpuType);
            this.SetParamSimple(map, prefix + "CreationTime", this.CreationTime);
            this.SetParamSimple(map, prefix + "EipAddress", this.EipAddress);
            this.SetParamSimple(map, prefix + "EksCiId", this.EksCiId);
            this.SetParamSimple(map, prefix + "EksCiName", this.EksCiName);
            this.SetParamObj(map, prefix + "EksCiVolume.", this.EksCiVolume);
            this.SetParamSimple(map, prefix + "GpuCount", this.GpuCount);
            this.SetParamSimple(map, prefix + "GpuType", this.GpuType);
            this.SetParamArrayObj(map, prefix + "InitContainers.", this.InitContainers);
            this.SetParamSimple(map, prefix + "Memory", this.Memory);
            this.SetParamSimple(map, prefix + "PersistStatus", this.PersistStatus);
            this.SetParamSimple(map, prefix + "PrivateIp", this.PrivateIp);
            this.SetParamSimple(map, prefix + "RestartPolicy", this.RestartPolicy);
            this.SetParamObj(map, prefix + "SecurityContext.", this.SecurityContext);
            this.SetParamArraySimple(map, prefix + "SecurityGroupIds.", this.SecurityGroupIds);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "SucceededTime", this.SucceededTime);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
        }
    }
}

