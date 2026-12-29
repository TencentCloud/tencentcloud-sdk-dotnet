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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class ModifyNotebookRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>notebook id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// <p>名称。不超过60个字符，仅支持中英文、数字、下划线&quot;_&quot;、短横&quot;-&quot;，只能以中英文、数字开头</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>（不允许修改）计算资源付费模式 ，可选值为：<br>PREPAID：预付费，即包年包月<br>POSTPAID_BY_HOUR：按小时后付费</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChargeType")]
        public string ChargeType{ get; set; }

        /// <summary>
        /// <p>计算资源配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceConf")]
        public ResourceConf ResourceConf{ get; set; }

        /// <summary>
        /// <p>是否自动停止</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoStopping")]
        public bool? AutoStopping{ get; set; }

        /// <summary>
        /// <p>是否访问公网</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DirectInternetAccess")]
        public bool? DirectInternetAccess{ get; set; }

        /// <summary>
        /// <p>是否ROOT权限</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RootAccess")]
        public bool? RootAccess{ get; set; }

        /// <summary>
        /// <p>是否上报日志</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogEnable")]
        public bool? LogEnable{ get; set; }

        /// <summary>
        /// <p>TI工作空间ID</p><p>使用非默认空间必须填写工作空间ID，使用默认空间无需填写工作空间ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TiProjectId")]
        public string TiProjectId{ get; set; }

        /// <summary>
        /// <p>资源组ID(for预付费)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupId")]
        public string ResourceGroupId{ get; set; }

        /// <summary>
        /// <p>（不允许修改）Vpc-Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// <p>（不允许修改）子网Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// <p>存储卷大小，单位GB</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeSizeInGB")]
        public ulong? VolumeSizeInGB{ get; set; }

        /// <summary>
        /// <p>（不允许修改）存储的类型。取值包含：<br>    FREE:    预付费的免费存储<br>    CLOUD_PREMIUM： 高性能云硬盘<br>    CLOUD_SSD： SSD云硬盘<br>    CFS:     CFS存储，包含NFS和turbo</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeSourceType")]
        public string VolumeSourceType{ get; set; }

        /// <summary>
        /// <p>（不允许修改）CFS存储的配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeSourceCFS")]
        public CFSConfig VolumeSourceCFS{ get; set; }

        /// <summary>
        /// <p>日志配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogConfig")]
        public LogConfig LogConfig{ get; set; }

        /// <summary>
        /// <p>生命周期脚本的ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LifecycleScriptId")]
        public string LifecycleScriptId{ get; set; }

        /// <summary>
        /// <p>默认GIT存储库的ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultCodeRepoId")]
        public string DefaultCodeRepoId{ get; set; }

        /// <summary>
        /// <p>其他GIT存储库的ID，最多3个</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdditionalCodeRepoIds")]
        public string[] AdditionalCodeRepoIds{ get; set; }

        /// <summary>
        /// <p>自动停止时间，单位小时</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutomaticStopTime")]
        public long? AutomaticStopTime{ get; set; }

        /// <summary>
        /// <p>标签配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// <p>数据配置，只支持WEDATA_HDFS</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataConfigs")]
        public DataConfig[] DataConfigs{ get; set; }

        /// <summary>
        /// <p>镜像信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageInfo")]
        public ImageInfo ImageInfo{ get; set; }

        /// <summary>
        /// <p>镜像类型，包括SYSTEM、TCR、CCR</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageType")]
        public string ImageType{ get; set; }

        /// <summary>
        /// <p>SSH配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SSHConfig")]
        public SSHConfig SSHConfig{ get; set; }

        /// <summary>
        /// <p>自定义环境变量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Envs")]
        public EnvVar[] Envs{ get; set; }

        /// <summary>
        /// <p>暴露容器端口配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExposePortConfig")]
        public ExposePortConfig ExposePortConfig{ get; set; }

        /// <summary>
        /// <p>系统盘信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemDiskConfig")]
        public SystemDiskConfig SystemDiskConfig{ get; set; }

        /// <summary>
        /// <p>描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Isaac Sim GUI 配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsaacSimConfig")]
        public IsaacSimConfig IsaacSimConfig{ get; set; }

        /// <summary>
        /// <p>开发机 worker 配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkerConfig")]
        public WorkerConfig WorkerConfig{ get; set; }

        /// <summary>
        /// <p>资源供应属性</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceSupplyAttribute")]
        public ResourceSupplyAttribute ResourceSupplyAttribute{ get; set; }

        /// <summary>
        /// <p>队列ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Queues")]
        public string[] Queues{ get; set; }

        /// <summary>
        /// <p>开发机调度策略</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SchedulePolicy")]
        public NotebookSchedulePolicy SchedulePolicy{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "ChargeType", this.ChargeType);
            this.SetParamObj(map, prefix + "ResourceConf.", this.ResourceConf);
            this.SetParamSimple(map, prefix + "AutoStopping", this.AutoStopping);
            this.SetParamSimple(map, prefix + "DirectInternetAccess", this.DirectInternetAccess);
            this.SetParamSimple(map, prefix + "RootAccess", this.RootAccess);
            this.SetParamSimple(map, prefix + "LogEnable", this.LogEnable);
            this.SetParamSimple(map, prefix + "TiProjectId", this.TiProjectId);
            this.SetParamSimple(map, prefix + "ResourceGroupId", this.ResourceGroupId);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "VolumeSizeInGB", this.VolumeSizeInGB);
            this.SetParamSimple(map, prefix + "VolumeSourceType", this.VolumeSourceType);
            this.SetParamObj(map, prefix + "VolumeSourceCFS.", this.VolumeSourceCFS);
            this.SetParamObj(map, prefix + "LogConfig.", this.LogConfig);
            this.SetParamSimple(map, prefix + "LifecycleScriptId", this.LifecycleScriptId);
            this.SetParamSimple(map, prefix + "DefaultCodeRepoId", this.DefaultCodeRepoId);
            this.SetParamArraySimple(map, prefix + "AdditionalCodeRepoIds.", this.AdditionalCodeRepoIds);
            this.SetParamSimple(map, prefix + "AutomaticStopTime", this.AutomaticStopTime);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamArrayObj(map, prefix + "DataConfigs.", this.DataConfigs);
            this.SetParamObj(map, prefix + "ImageInfo.", this.ImageInfo);
            this.SetParamSimple(map, prefix + "ImageType", this.ImageType);
            this.SetParamObj(map, prefix + "SSHConfig.", this.SSHConfig);
            this.SetParamArrayObj(map, prefix + "Envs.", this.Envs);
            this.SetParamObj(map, prefix + "ExposePortConfig.", this.ExposePortConfig);
            this.SetParamObj(map, prefix + "SystemDiskConfig.", this.SystemDiskConfig);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamObj(map, prefix + "IsaacSimConfig.", this.IsaacSimConfig);
            this.SetParamObj(map, prefix + "WorkerConfig.", this.WorkerConfig);
            this.SetParamObj(map, prefix + "ResourceSupplyAttribute.", this.ResourceSupplyAttribute);
            this.SetParamArraySimple(map, prefix + "Queues.", this.Queues);
            this.SetParamObj(map, prefix + "SchedulePolicy.", this.SchedulePolicy);
        }
    }
}

