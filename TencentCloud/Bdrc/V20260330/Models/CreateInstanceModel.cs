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

namespace TencentCloud.Bdrc.V20260330.Models
{
    using System.Collections.Generic;

    public class CreateInstanceModel : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>源CVM ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceInstanceId")]
        public string SourceInstanceId{ get; set; }

        /// <summary>
        /// <p>实例计费模式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceChargeType")]
        public string InstanceChargeType{ get; set; }

        /// <summary>
        /// <p>实例所在的位置。通过该参数可以指定实例所属可用区，所属项目等属性。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Placement")]
        public Placement Placement{ get; set; }

        /// <summary>
        /// <p>镜像ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageId")]
        public string ImageId{ get; set; }

        /// <summary>
        /// <p>指定系统盘规格</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemDisk")]
        public DiskModel SystemDisk{ get; set; }

        /// <summary>
        /// <p>预付费模式，即包年包月相关参数设置。通过该参数可以指定包年包月实例的购买时长、是否设置自动续费等属性。若指定实例的付费模式为预付费则该参数必传。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceChargePrepaid")]
        public InstanceChargePrepaid InstanceChargePrepaid{ get; set; }

        /// <summary>
        /// <p>实例类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public string InstanceType{ get; set; }

        /// <summary>
        /// <p>指定数据盘规格列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataDisks")]
        public DiskModel[] DataDisks{ get; set; }

        /// <summary>
        /// <p>私有网络相关信息配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VirtualPrivateCloud")]
        public VirtualPrivateCloud VirtualPrivateCloud{ get; set; }

        /// <summary>
        /// <p>公网带宽相关信息设置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InternetAccessible")]
        public InternetAccessible InternetAccessible{ get; set; }

        /// <summary>
        /// <p>实例显示名称。不传则新实例名为&quot;未命名&quot;。最大长度不能超60个字节。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// <p>实例登录设置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginSettings")]
        public LoginSettings LoginSettings{ get; set; }

        /// <summary>
        /// <p>增强服务配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnhancedService")]
        public EnhancedService EnhancedService{ get; set; }

        /// <summary>
        /// <p>竞价实例最高出价</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpotPrice")]
        public string SpotPrice{ get; set; }

        /// <summary>
        /// <p>实例主机名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostName")]
        public string HostName{ get; set; }

        /// <summary>
        /// <p>提供给实例使用的用户数据</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserData")]
        public string UserData{ get; set; }

        /// <summary>
        /// <p>放置群组ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisasterRecoverGroupIds")]
        public string[] DisasterRecoverGroupIds{ get; set; }

        /// <summary>
        /// <p>关机计费模式，默认关机收费（KEEP_CHARGING / STOP_CHARGING），仅 CreateInstanceCopyPair 场景生效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StoppedMode")]
        public string StoppedMode{ get; set; }

        /// <summary>
        /// <p>容灾演练使用的复制对ID，仅 CreateInstanceDrillPairs 场景生效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CopyPairId")]
        public string CopyPairId{ get; set; }

        /// <summary>
        /// <p>容灾演练的恢复时间点，仅 CreateInstanceDrillPairs 场景生效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecoveryTime")]
        public string RecoveryTime{ get; set; }

        /// <summary>
        /// <p>创建复制对场景使用，目标端加密盘使用的 KMS ID 信息，只有生产端 CVM 包含加密盘时需要传。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskKmsInfos")]
        public DiskKmsInfo[] DiskKmsInfos{ get; set; }

        /// <summary>
        /// <p>实例所属安全组。若不指定该参数，则绑定指定项目下的默认安全组，如默认安全组不存在则将自动创建。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroupIds")]
        public string[] SecurityGroupIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SourceInstanceId", this.SourceInstanceId);
            this.SetParamSimple(map, prefix + "InstanceChargeType", this.InstanceChargeType);
            this.SetParamObj(map, prefix + "Placement.", this.Placement);
            this.SetParamSimple(map, prefix + "ImageId", this.ImageId);
            this.SetParamObj(map, prefix + "SystemDisk.", this.SystemDisk);
            this.SetParamObj(map, prefix + "InstanceChargePrepaid.", this.InstanceChargePrepaid);
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamArrayObj(map, prefix + "DataDisks.", this.DataDisks);
            this.SetParamObj(map, prefix + "VirtualPrivateCloud.", this.VirtualPrivateCloud);
            this.SetParamObj(map, prefix + "InternetAccessible.", this.InternetAccessible);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamObj(map, prefix + "LoginSettings.", this.LoginSettings);
            this.SetParamObj(map, prefix + "EnhancedService.", this.EnhancedService);
            this.SetParamSimple(map, prefix + "SpotPrice", this.SpotPrice);
            this.SetParamSimple(map, prefix + "HostName", this.HostName);
            this.SetParamSimple(map, prefix + "UserData", this.UserData);
            this.SetParamArraySimple(map, prefix + "DisasterRecoverGroupIds.", this.DisasterRecoverGroupIds);
            this.SetParamSimple(map, prefix + "StoppedMode", this.StoppedMode);
            this.SetParamSimple(map, prefix + "CopyPairId", this.CopyPairId);
            this.SetParamSimple(map, prefix + "RecoveryTime", this.RecoveryTime);
            this.SetParamArrayObj(map, prefix + "DiskKmsInfos.", this.DiskKmsInfos);
            this.SetParamArraySimple(map, prefix + "SecurityGroupIds.", this.SecurityGroupIds);
        }
    }
}

