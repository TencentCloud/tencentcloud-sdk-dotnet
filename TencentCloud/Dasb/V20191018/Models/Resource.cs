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

namespace TencentCloud.Dasb.V20191018.Models
{
    using System.Collections.Generic;

    public class Resource : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 服务实例ID，如bh-saas-s3ed4r5e
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// 地域编码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApCode")]
        public string ApCode{ get; set; }

        /// <summary>
        /// 服务实例规格信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SvArgs")]
        public string SvArgs{ get; set; }

        /// <summary>
        /// VPC ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// 服务规格对应的资产数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nodes")]
        public ulong? Nodes{ get; set; }

        /// <summary>
        /// 自动续费标记，0 - 表示默认状态，1 - 表示自动续费，2 - 表示明确不自动续费
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RenewFlag")]
        public ulong? RenewFlag{ get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public string ExpireTime{ get; set; }

        /// <summary>
        /// 资源状态，0 - 未初始化，1 - 正常，2 - 隔离，3 - 销毁，4 - 初始化失败，5 - 初始化中
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// 服务实例名，如T-Sec-堡垒机（SaaS型）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceName")]
        public string ResourceName{ get; set; }

        /// <summary>
        /// 定价模型ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Pid")]
        public ulong? Pid{ get; set; }

        /// <summary>
        /// 资源创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 商品码, p_cds_dasb
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductCode")]
        public string ProductCode{ get; set; }

        /// <summary>
        /// 子商品码, sp_cds_dasb_bh_saas
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubProductCode")]
        public string SubProductCode{ get; set; }

        /// <summary>
        /// 可用区
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// 是否过期，true-过期，false-未过期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Expired")]
        public bool? Expired{ get; set; }

        /// <summary>
        /// 是否开通，true-开通，false-未开通
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Deployed")]
        public bool? Deployed{ get; set; }

        /// <summary>
        /// 开通服务的 VPC 名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcName")]
        public string VpcName{ get; set; }

        /// <summary>
        /// 开通服务的 VPC 对应的网段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcCidrBlock")]
        public string VpcCidrBlock{ get; set; }

        /// <summary>
        /// 开通服务的子网ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// 开通服务的子网名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetName")]
        public string SubnetName{ get; set; }

        /// <summary>
        /// 开通服务的子网网段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CidrBlock")]
        public string CidrBlock{ get; set; }

        /// <summary>
        /// 外部IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIpSet")]
        public string[] PublicIpSet{ get; set; }

        /// <summary>
        /// 内部IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateIpSet")]
        public string[] PrivateIpSet{ get; set; }

        /// <summary>
        /// 服务开通的高级功能列表，如:[DB]
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModuleSet")]
        public string[] ModuleSet{ get; set; }

        /// <summary>
        /// 已使用的授权点数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedNodes")]
        public ulong? UsedNodes{ get; set; }

        /// <summary>
        /// 扩展点数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtendPoints")]
        public ulong? ExtendPoints{ get; set; }

        /// <summary>
        /// 带宽扩展包个数(4M)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PackageBandwidth")]
        public ulong? PackageBandwidth{ get; set; }

        /// <summary>
        /// 授权点数扩展包个数(50点)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PackageNode")]
        public ulong? PackageNode{ get; set; }

        /// <summary>
        /// 日志投递规格信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogDeliveryArgs")]
        public string LogDeliveryArgs{ get; set; }

        /// <summary>
        /// 堡垒机资源LB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClbSet")]
        public Clb[] ClbSet{ get; set; }

        /// <summary>
        /// 网络域个数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainCount")]
        public long? DomainCount{ get; set; }

        /// <summary>
        /// 已使用网络域个数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedDomainCount")]
        public ulong? UsedDomainCount{ get; set; }

        /// <summary>
        /// 0 非试用版，1 试用版
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Trial")]
        public ulong? Trial{ get; set; }

        /// <summary>
        /// cdc集群id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CdcClusterId")]
        public string CdcClusterId{ get; set; }

        /// <summary>
        /// 日志投递规格信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogDelivery")]
        public string LogDelivery{ get; set; }

        /// <summary>
        /// 部署模式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeployModel")]
        public long? DeployModel{ get; set; }

        /// <summary>
        /// 0 默认值，非内网访问，1 内网访问，2 内网访问开通中，3 内网访问关闭中
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntranetAccess")]
        public ulong? IntranetAccess{ get; set; }

        /// <summary>
        /// 内网访问的ip
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntranetPrivateIpSet")]
        public string[] IntranetPrivateIpSet{ get; set; }

        /// <summary>
        /// 开通内网访问的vpc
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntranetVpcId")]
        public string IntranetVpcId{ get; set; }

        /// <summary>
        /// 开通内网访问vpc的网段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntranetVpcCidr")]
        public string IntranetVpcCidr{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "ApCode", this.ApCode);
            this.SetParamSimple(map, prefix + "SvArgs", this.SvArgs);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "Nodes", this.Nodes);
            this.SetParamSimple(map, prefix + "RenewFlag", this.RenewFlag);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ResourceName", this.ResourceName);
            this.SetParamSimple(map, prefix + "Pid", this.Pid);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "ProductCode", this.ProductCode);
            this.SetParamSimple(map, prefix + "SubProductCode", this.SubProductCode);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "Expired", this.Expired);
            this.SetParamSimple(map, prefix + "Deployed", this.Deployed);
            this.SetParamSimple(map, prefix + "VpcName", this.VpcName);
            this.SetParamSimple(map, prefix + "VpcCidrBlock", this.VpcCidrBlock);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "SubnetName", this.SubnetName);
            this.SetParamSimple(map, prefix + "CidrBlock", this.CidrBlock);
            this.SetParamArraySimple(map, prefix + "PublicIpSet.", this.PublicIpSet);
            this.SetParamArraySimple(map, prefix + "PrivateIpSet.", this.PrivateIpSet);
            this.SetParamArraySimple(map, prefix + "ModuleSet.", this.ModuleSet);
            this.SetParamSimple(map, prefix + "UsedNodes", this.UsedNodes);
            this.SetParamSimple(map, prefix + "ExtendPoints", this.ExtendPoints);
            this.SetParamSimple(map, prefix + "PackageBandwidth", this.PackageBandwidth);
            this.SetParamSimple(map, prefix + "PackageNode", this.PackageNode);
            this.SetParamSimple(map, prefix + "LogDeliveryArgs", this.LogDeliveryArgs);
            this.SetParamArrayObj(map, prefix + "ClbSet.", this.ClbSet);
            this.SetParamSimple(map, prefix + "DomainCount", this.DomainCount);
            this.SetParamSimple(map, prefix + "UsedDomainCount", this.UsedDomainCount);
            this.SetParamSimple(map, prefix + "Trial", this.Trial);
            this.SetParamSimple(map, prefix + "CdcClusterId", this.CdcClusterId);
            this.SetParamSimple(map, prefix + "LogDelivery", this.LogDelivery);
            this.SetParamSimple(map, prefix + "DeployModel", this.DeployModel);
            this.SetParamSimple(map, prefix + "IntranetAccess", this.IntranetAccess);
            this.SetParamArraySimple(map, prefix + "IntranetPrivateIpSet.", this.IntranetPrivateIpSet);
            this.SetParamSimple(map, prefix + "IntranetVpcId", this.IntranetVpcId);
            this.SetParamSimple(map, prefix + "IntranetVpcCidr", this.IntranetVpcCidr);
        }
    }
}

